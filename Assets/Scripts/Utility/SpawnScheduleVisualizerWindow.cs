#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SpawnScheduleVisualizerWindow : EditorWindow
{
    private enum ViewTab
    {
        OverviewAndBars,
        BossCurve,
        DetailTable
    }

    private SpawnScheduleSO targetSchedule;
    private float totalSimulationTime = 300f;        // 可視化する合計時間（秒）
    private float bucketStep = 10f;                  // 集計する時間刻み（秒）
    private float customBaseDurability = 0f;         // 0なら候補EnemyDataSOの平均耐久力を使用
    private int assumedExpGainRatePercent = 100;     // 撃破して経験値に変換される割合の目安(%)

    private ViewTab currentTab = ViewTab.OverviewAndBars;
    private Vector2 scrollPos;

    private readonly List<TimeBucketResult> bucketResults = new List<TimeBucketResult>();
    private readonly List<BossSpawnPreview> bossPreviews = new List<BossSpawnPreview>();

    private struct CandidateInfo
    {
        public string name;
        public Sprite sprite;
        public float baseDurability;
        public float expectedSpawnsInBucket;
    }

    private struct TimeBucketResult
    {
        public float startTime;
        public float endTime;
        public int resetCountAtStart;
        public bool hasResetInBucket;
        public float spawnIntervalAtStart;
        public float significantMultiplierAtStart;
        public float normalDurabilityMultiplierAtStart;
        public float representativeNormalDurability;
        public int estimatedNormalSpawns;
        public int estimatedExpItemsInBucket;
        public float estimatedReachableLevelAtEnd;
        public List<CandidateInfo> candidates;
        public bool hasBossSpawn;
        public int bossInitialSummonCount;
        public string bossSummonBreakdown;
    }

    private struct BossSpawnPreview
    {
        public int spawnCount;
        public float triggerTime;
        public float actualSpawnTime;
        public string bossName;
        public Sprite bossSprite;
        public float baseDurability;
        public float scaledDurability;
        public float significantMultiplier;
        public int bossExpItemCount;
        public int baseSummonCount;
        public int initialSummonCount;
        public string summonCycleSummary;
    }

    [MenuItem("Tools/Enemy Spawn Schedule Visualizer")]
    public static void OpenWindow()
    {
        var window = GetWindow<SpawnScheduleVisualizerWindow>("Spawn Visualizer");
        window.minSize = new Vector2(820f, 500f);
    }

    private void OnSelectionChange()
    {
        if (Selection.activeObject is SpawnScheduleSO so)
        {
            targetSchedule = so;
            Recalculate();
            Repaint();
        }
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(6f);
        EditorGUILayout.LabelField("敵スポーン ＆ 成長バランス 可視化ツール", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        targetSchedule = (SpawnScheduleSO)EditorGUILayout.ObjectField(
            "Spawn Schedule SO",
            targetSchedule,
            typeof(SpawnScheduleSO),
            false
        );

        using (new EditorGUILayout.HorizontalScope())
        {
            totalSimulationTime = Mathf.Max(1f, EditorGUILayout.FloatField("シミュレーション時間 (秒)", totalSimulationTime));
            bucketStep = Mathf.Clamp(EditorGUILayout.FloatField("集計ステップ (秒)", bucketStep), 0.5f, totalSimulationTime);
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            customBaseDurability = Mathf.Max(
                0f,
                EditorGUILayout.FloatField(
                    new GUIContent("通常敵 耐久基準値 (0=自動)", "0の場合は出現候補EnemyDataSOのdurability平均を使用します。"),
                    customBaseDurability
                )
            );
            assumedExpGainRatePercent = EditorGUILayout.IntSlider(
                new GUIContent("経験値回収率の目安 (%)", "スポーン数に対する経験値獲得率の仮定値（ExpManager連動目安）"),
                assumedExpGainRatePercent,
                0,
                100
            );
        }

        if (GUILayout.Button("再計算", GUILayout.Height(24f)) || EditorGUI.EndChangeCheck())
        {
            Recalculate();
        }

        EditorGUILayout.Space(6f);

        if (targetSchedule == null)
        {
            EditorGUILayout.HelpBox("SpawnScheduleSO アセットを指定するか、Project ビューで選択してください。", MessageType.Info);
            return;
        }

        var soSerialized = new SerializedObject(targetSchedule);
        var enemyDatasProp = soSerialized.FindProperty("enemyDatas");
        int enemyDataCount = enemyDatasProp != null ? enemyDatasProp.arraySize : 0;

        if (enemyDataCount == 0)
        {
            EditorGUILayout.HelpBox("SpawnScheduleSO の enemyDatas が空です。敵データを設定してください。", MessageType.Warning);
            return;
        }

        DrawSummaryHeader(soSerialized, enemyDataCount);
        EditorGUILayout.Space(6f);

        currentTab = (ViewTab)GUILayout.Toolbar(
            (int)currentTab,
            new[] { "出現数＆間隔グラフ", "ボス耐久＆召喚推移", "時間帯別 詳細テーブル" }
        );

        EditorGUILayout.Space(6f);

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        switch (currentTab)
        {
            case ViewTab.OverviewAndBars:
                DrawTimelineBars();
                break;
            case ViewTab.BossCurve:
                DrawBossCurve();
                break;
            case ViewTab.DetailTable:
                DrawDetailTable();
                break;
        }
        EditorGUILayout.EndScrollView();
    }

    private void DrawSummaryHeader(SerializedObject soSerialized, int enemyDataCount)
    {
        var bossDataProp = soSerialized.FindProperty("bossData");
        var bossIntervalProp = soSerialized.FindProperty("bossSpawnInterval");
        var resetIntervalProp = soSerialized.FindProperty("spawnIntervalResetInterval");
        var resetDecrementProp = soSerialized.FindProperty("defaultSpawnIntervalDecrement");

        EnemyDataSO bossData = bossDataProp != null ? bossDataProp.objectReferenceValue as EnemyDataSO : null;
        string bossName = bossData != null ? bossData.name : "Boss (未設定)";
        float bossInterval = bossIntervalProp != null ? Mathf.Max(0.1f, bossIntervalProp.floatValue) : 60f;
        float resetInterval = resetIntervalProp != null ? Mathf.Max(0.01f, resetIntervalProp.floatValue) : 60f;
        float resetDecrement = resetDecrementProp != null ? Mathf.Max(0f, resetDecrementProp.floatValue) : 0.5f;

        int totalSpawns = 0;
        int totalExpItems = 0;
        float finalEstimatedLevel = 0f;

        foreach (var b in bucketResults)
        {
            totalSpawns += b.estimatedNormalSpawns;
            totalExpItems += b.estimatedExpItemsInBucket;
            finalEstimatedLevel = b.estimatedReachableLevelAtEnd;
        }

        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.LabelField(
                $"通常敵: {enemyDataCount}種 ｜ ボス: {bossName} (間隔: {bossInterval:0.#}s / 出現予定: {bossPreviews.Count}回)",
                EditorStyles.label
            );
            EditorGUILayout.LabelField(
                $"周期リセット: {resetInterval:0.##}s毎 (基準 -{resetDecrement:0.##}s) ｜ 想定通常スポーン: 約{totalSpawns}体 ｜ 想定経験値: 約{totalExpItems}個 (到達Lv目安: Lv.{finalEstimatedLevel:0.#})",
                EditorStyles.label
            );
            EditorGUILayout.LabelField(targetSchedule.GetDifficultySummary(), EditorStyles.wordWrappedLabel);
        }
    }

    private void DrawTimelineBars()
    {
        int maxSpawns = 1;
        foreach (var b in bucketResults)
        {
            if (b.estimatedNormalSpawns > maxSpawns)
            {
                maxSpawns = b.estimatedNormalSpawns;
            }
        }

        foreach (var b in bucketResults)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField($"{b.startTime,4:0.#}s-{b.endTime,4:0.#}s", GUILayout.Width(82f));

                float ratio = Mathf.Clamp01((float)b.estimatedNormalSpawns / maxSpawns);
                Rect barRect = GUILayoutUtility.GetRect(140f, 18f, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(barRect, new Color(0.18f, 0.18f, 0.18f, 1f));

                Color fillColor = b.significantMultiplierAtStart > 1.01f
                    ? new Color(0.92f, 0.45f, 0.25f, 1f)
                    : (b.hasResetInBucket ? new Color(0.2f, 0.72f, 0.55f, 1f) : new Color(0.25f, 0.62f, 0.95f, 1f));

                Rect fillRect = new Rect(barRect.x, barRect.y, barRect.width * ratio, barRect.height);
                EditorGUI.DrawRect(fillRect, fillColor);

                string bossTag = b.hasBossSpawn ? $" [BOSS 召喚:{b.bossInitialSummonCount}体]" : string.Empty;
                string resetTag = b.hasResetInBucket ? $" [RESET#{b.resetCountAtStart + 1}]" : string.Empty;
                string sigTag = b.significantMultiplierAtStart > 1.01f ? $" [大幅x{b.significantMultiplierAtStart:0.##}]" : string.Empty;

                string label = $" 約{b.estimatedNormalSpawns}体 (間隔:{b.spawnIntervalAtStart:0.##}s / 耐久x{b.normalDurabilityMultiplierAtStart:0.##} / Lv.{b.estimatedReachableLevelAtEnd:0.#}){resetTag}{sigTag}{bossTag}";
                GUI.Label(barRect, label, EditorStyles.whiteMiniLabel);
            }
        }
    }

    private void DrawBossCurve()
    {
        if (bossPreviews.Count == 0)
        {
            EditorGUILayout.HelpBox("指定したシミュレーション時間内にボス出現予定はありません。", MessageType.Info);
            return;
        }

        float maxHp = 1f;
        foreach (var bp in bossPreviews)
        {
            if (bp.scaledDurability > maxHp) maxHp = bp.scaledDurability;
        }

        foreach (var bp in bossPreviews)
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                if (bp.bossSprite != null)
                {
                    Texture2D tex = AssetPreview.GetAssetPreview(bp.bossSprite) ?? bp.bossSprite.texture;
                    GUILayout.Label(tex, GUILayout.Width(32f), GUILayout.Height(32f));
                }
                else
                {
                    GUILayout.Space(36f);
                }

                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField(
                        $"#{bp.spawnCount} {bp.bossName} — 発生: {bp.triggerTime:0.#}s (実出現: {bp.actualSpawnTime:0.#}s) ｜ 大幅倍率: x{bp.significantMultiplier:0.##}",
                        EditorStyles.boldLabel
                    );

                    EditorGUILayout.LabelField(
                        $"召喚数: 初回 {bp.initialSummonCount}体 (基礎: {bp.baseSummonCount}) ｜ サイクル推移: {bp.summonCycleSummary}",
                        EditorStyles.label
                    );

                    float hpRatio = Mathf.Clamp01(bp.scaledDurability / maxHp);
                    Rect barRect = GUILayoutUtility.GetRect(120f, 16f, GUILayout.ExpandWidth(true));
                    EditorGUI.DrawRect(barRect, new Color(0.2f, 0.2f, 0.2f, 1f));
                    EditorGUI.DrawRect(
                        new Rect(barRect.x, barRect.y, barRect.width * hpRatio, barRect.height),
                        new Color(0.85f, 0.28f, 0.32f, 1f)
                    );
                    GUI.Label(
                        barRect,
                        $" 耐久力: {bp.scaledDurability:0.#} (基礎: {bp.baseDurability:0.#} / EXP目安: {bp.bossExpItemCount}個)",
                        EditorStyles.whiteMiniLabel
                    );
                }
            }
        }
    }

    private void DrawDetailTable()
    {
        using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
        {
            GUILayout.Label("時間帯", GUILayout.Width(78f));
            GUILayout.Label("周期", GUILayout.Width(52f));
            GUILayout.Label("間隔", GUILayout.Width(54f));
            GUILayout.Label("耐久倍率", GUILayout.Width(64f));
            GUILayout.Label("想定耐久", GUILayout.Width(64f));
            GUILayout.Label("出現数", GUILayout.Width(54f));
            GUILayout.Label("Lv目安", GUILayout.Width(56f));
            GUILayout.Label("出現候補の敵 (アイコン / 名前 / 期待数)");
        }

        foreach (var b in bucketResults)
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField($"{b.startTime:0.#}〜{b.endTime:0.#}s", GUILayout.Width(78f));
                EditorGUILayout.LabelField($"#{b.resetCountAtStart}{(b.hasResetInBucket ? "!" : "")}", GUILayout.Width(52f));
                EditorGUILayout.LabelField($"{b.spawnIntervalAtStart:0.##}s", GUILayout.Width(54f));
                EditorGUILayout.LabelField($"x{b.normalDurabilityMultiplierAtStart:0.##}", GUILayout.Width(64f));
                EditorGUILayout.LabelField($"{b.representativeNormalDurability:0.#}", GUILayout.Width(64f));
                EditorGUILayout.LabelField($"~{b.estimatedNormalSpawns}", GUILayout.Width(54f));
                EditorGUILayout.LabelField($"Lv.{b.estimatedReachableLevelAtEnd:0.#}", GUILayout.Width(56f));

                using (new EditorGUILayout.VerticalScope())
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        foreach (var c in b.candidates)
                        {
                            using (new EditorGUILayout.HorizontalScope(GUILayout.Width(135f)))
                            {
                                if (c.sprite != null)
                                {
                                    Texture2D tex = AssetPreview.GetAssetPreview(c.sprite) ?? c.sprite.texture;
                                    GUILayout.Label(tex, GUILayout.Width(20f), GUILayout.Height(20f));
                                }
                                else
                                {
                                    GUILayout.Space(24f);
                                }

                                EditorGUILayout.LabelField($"{c.name}\n(~{c.expectedSpawnsInBucket:0.#})", GUILayout.Width(105f), GUILayout.Height(28f));
                            }
                        }
                    }

                    if (b.hasBossSpawn)
                    {
                        EditorGUILayout.LabelField(
                            $"★ ボス出現予定 — 初回召喚: {b.bossInitialSummonCount}体 ({b.bossSummonBreakdown})",
                            EditorStyles.boldLabel
                        );
                    }
                }
            }
        }
    }

    private int ResolveBaseBossSummonCount(EnemyDataSO bossData)
    {
        EnemyBossController bossController = FindAnyObjectByType<EnemyBossController>();
        if (bossController == null && bossData != null && bossData.enemyBasePrefab != null)
        {
            bossController = bossData.enemyBasePrefab.GetComponent<EnemyBossController>();
        }

        if (bossController != null)
        {
            var bossSo = new SerializedObject(bossController);
            var baseSummonProp = bossSo.FindProperty("baseSummonCount");
            if (baseSummonProp != null)
            {
                return Mathf.Max(0, baseSummonProp.intValue);
            }
        }

        return 3; // EnemyBossController の既定値
    }

    private static string BuildSummonCycleSummary(SpawnScheduleSO schedule, int baseSummonCount, int bossSpawnCount, float elapsedTime)
    {
        var parts = new List<string>(3);
        for (int cycle = 0; cycle < 3; cycle++)
        {
            int count = schedule.GetBossSummonCount(baseSummonCount, cycle, bossSpawnCount, elapsedTime);
            parts.Add($"{cycle + 1}回目:{count}体");
        }
        return string.Join(" / ", parts);
    }

    private void Recalculate()
    {
        bucketResults.Clear();
        bossPreviews.Clear();

        if (targetSchedule == null) return;

        var soSerialized = new SerializedObject(targetSchedule);
        var enemyDatasProp = soSerialized.FindProperty("enemyDatas");
        var bossDataProp = soSerialized.FindProperty("bossData");
        var bossIntervalProp = soSerialized.FindProperty("bossSpawnInterval");
        var resetIntervalProp = soSerialized.FindProperty("spawnIntervalResetInterval");

        var controller = FindAnyObjectByType<EnemySpawnController>();
        var bossDelayProp = controller != null
            ? new SerializedObject(controller).FindProperty("bossSpawnDelay")
            : null;
        float bossSpawnDelay = bossDelayProp != null ? Mathf.Max(0f, bossDelayProp.floatValue) : 1f;

        int enemyDataCount = enemyDatasProp != null ? enemyDatasProp.arraySize : 0;
        if (enemyDataCount == 0) return;

        float bossInterval = bossIntervalProp != null ? Mathf.Max(0.1f, bossIntervalProp.floatValue) : 60f;
        float resetInterval = resetIntervalProp != null ? Mathf.Max(0.01f, resetIntervalProp.floatValue) : 60f;

        EnemyDataSO bossData = bossDataProp != null ? bossDataProp.objectReferenceValue as EnemyDataSO : null;
        string bossName = bossData != null ? bossData.name : "Boss";
        Sprite bossSprite = bossData != null ? bossData.sprite : null;
        float bossBaseDurability = bossData != null ? bossData.durability : 100f;
        int baseBossSummonCount = ResolveBaseBossSummonCount(bossData);

        // ボス出現リストの事前作成
        int bossCount = 0;
        while (true)
        {
            float triggerTime = bossInterval * (bossCount + 1);
            if (triggerTime > totalSimulationTime) break;

            bossCount++;
            float sigMult = targetSchedule.GetSignificantDifficultyMultiplier(triggerTime);
            float scaledHp = targetSchedule.GetBossDurability(bossBaseDurability, bossCount, triggerTime);
            int initialSummon = targetSchedule.GetBossSummonCount(baseBossSummonCount, 0, bossCount, triggerTime);
            string cycleSummary = BuildSummonCycleSummary(targetSchedule, baseBossSummonCount, bossCount, triggerTime);

            bossPreviews.Add(new BossSpawnPreview
            {
                spawnCount = bossCount,
                triggerTime = triggerTime,
                actualSpawnTime = triggerTime + bossSpawnDelay,
                bossName = bossName,
                bossSprite = bossSprite,
                baseDurability = bossBaseDurability,
                scaledDurability = scaledHp,
                significantMultiplier = sigMult,
                bossExpItemCount = ExpManager.BossExpSpawnAmoount,
                baseSummonCount = baseBossSummonCount,
                initialSummonCount = initialSummon,
                summonCycleSummary = cycleSummary
            });
        }

        float microStep = Mathf.Clamp(Mathf.Min(0.1f, bucketStep * 0.1f), 0.02f, 0.5f);
        float accumulatedForSpawn = 0f;
        int prevResetCount = Mathf.FloorToInt(0f / resetInterval);
        int nextBossIndex = 0;
        int cumulativeExpItems = 0;
        float gainRate = assumedExpGainRatePercent / 100f;

        for (float bucketStart = 0f; bucketStart < totalSimulationTime - 0.0001f; bucketStart += bucketStep)
        {
            float bucketEnd = Mathf.Min(bucketStart + bucketStep, totalSimulationTime);

            float intervalAtStart = targetSchedule.GetSpawnInterval(bucketStart);
            int resetCountAtStart = Mathf.FloorToInt(bucketStart / resetInterval);
            float sigMultAtStart = targetSchedule.GetSignificantDifficultyMultiplier(bucketStart);

            targetSchedule.AddCheckEnemy(out int addedEnemyCount, bucketStart);
            int maxIndex = addedEnemyCount % enemyDataCount;

            var rawCandidates = new List<(string name, Sprite sprite, float durability)>();
            float durabilitySum = 0f;

            for (int i = 0; i <= maxIndex && i < enemyDataCount; i++)
            {
                var elem = enemyDatasProp.GetArrayElementAtIndex(i);
                EnemyDataSO enemySo = elem.objectReferenceValue as EnemyDataSO;

                string eName = enemySo != null ? enemySo.name : $"Enemy[{i}]";
                Sprite eSprite = enemySo != null ? enemySo.sprite : null;
                float eDur = enemySo != null ? enemySo.durability : 10f;

                rawCandidates.Add((eName, eSprite, eDur));
                durabilitySum += eDur;
            }

            float baseDurForCalc = customBaseDurability > 0f
                ? customBaseDurability
                : (rawCandidates.Count > 0 ? durabilitySum / rawCandidates.Count : 10f);

            float incrementedDurability = targetSchedule.GetIncrementedDurability(baseDurForCalc, bucketStart);
            float durMultiplier = baseDurForCalc > 0f
                ? incrementedDurability / baseDurForCalc
                : 1f;

            int spawnsInBucket = 0;
            bool bossInBucket = false;
            int bossInitialSummonInBucket = 0;
            string bossSummonBreakdownInBucket = string.Empty;
            bool resetInBucket = false;
            int bucketExpItems = 0;

            for (float t = bucketStart; t < bucketEnd - 0.0001f; t += microStep)
            {
                float dt = Mathf.Min(microStep, bucketEnd - t);
                float currentElapsed = t + dt;

                int currentResetCount = Mathf.FloorToInt(currentElapsed / resetInterval);
                if (currentResetCount > prevResetCount)
                {
                    resetInBucket = true;
                    prevResetCount = currentResetCount;
                }

                while (nextBossIndex < bossPreviews.Count && currentElapsed > bossPreviews[nextBossIndex].triggerTime)
                {
                    BossSpawnPreview bp = bossPreviews[nextBossIndex];
                    bossInBucket = true;
                    bossInitialSummonInBucket = bp.initialSummonCount;
                    bossSummonBreakdownInBucket = bp.summonCycleSummary;
                    bucketExpItems += Mathf.RoundToInt(ExpManager.BossExpSpawnAmoount * gainRate);
                    nextBossIndex++;
                }

                float currentInterval = targetSchedule.GetSpawnInterval(currentElapsed);
                accumulatedForSpawn += dt;
                if (accumulatedForSpawn >= currentInterval)
                {
                    spawnsInBucket++;
                    bucketExpItems += Mathf.RoundToInt(1f * gainRate);
                    accumulatedForSpawn -= currentInterval;
                }
            }

            cumulativeExpItems += bucketExpItems;
            float reachableLevel = EstimateLevelFromExpCount(cumulativeExpItems);

            var candidateInfos = new List<CandidateInfo>();
            float expectedPerCandidate = rawCandidates.Count > 0
                ? (float)spawnsInBucket / rawCandidates.Count
                : 0f;

            foreach (var rc in rawCandidates)
            {
                candidateInfos.Add(new CandidateInfo
                {
                    name = rc.name,
                    sprite = rc.sprite,
                    baseDurability = rc.durability,
                    expectedSpawnsInBucket = expectedPerCandidate
                });
            }

            bucketResults.Add(new TimeBucketResult
            {
                startTime = bucketStart,
                endTime = bucketEnd,
                resetCountAtStart = resetCountAtStart,
                hasResetInBucket = resetInBucket,
                spawnIntervalAtStart = intervalAtStart,
                significantMultiplierAtStart = sigMultAtStart,
                normalDurabilityMultiplierAtStart = durMultiplier,
                representativeNormalDurability = incrementedDurability,
                estimatedNormalSpawns = spawnsInBucket,
                estimatedExpItemsInBucket = bucketExpItems,
                estimatedReachableLevelAtEnd = reachableLevel,
                candidates = candidateInfos,
                hasBossSpawn = bossInBucket,
                bossInitialSummonCount = bossInitialSummonInBucket,
                bossSummonBreakdown = bossSummonBreakdownInBucket
            });
        }
    }

    private static float EstimateLevelFromExpCount(int totalExpItems)
    {
        int remainingExp = totalExpItems;
        int level = 0;

        while (true)
        {
            int req = ExpManager.GetRequiredExp(level);
            if (req <= 0 || remainingExp < req)
            {
                return req > 0 ? level + (float)remainingExp / req : level;
            }
            remainingExp -= req;
            level++;
        }
    }
}
#endif
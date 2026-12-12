using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SpawnScheduleVisualizerWindow : EditorWindow
{
    private SpawnScheduleSO targetSchedule;
    private float totalSimulationTime = 180f;        // 可視化する合計時間（秒）
    private float bucketStep = 10f;                  // 集計する時間刻み（秒）
    private float customBaseDurability = 0f;         // 0なら候補EnemyDataSOのdurabilityを使用、0より大きければ固定基準値を使用

    private Vector2 scrollPos;
    private readonly List<TimeBucketResult> results = new List<TimeBucketResult>();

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
        public float durabilityMultiplierAtStart;
        public float representativeDurabilityAtStart;
        public int estimatedNormalSpawns;
        public int maxEnemyIndexInclusive;
        public List<CandidateInfo> candidates;
        public bool hasBossSpawn;
    }

    [MenuItem("Tools/Enemy Spawn Schedule Visualizer")]
    public static void OpenWindow()
    {
        var window = GetWindow<SpawnScheduleVisualizerWindow>("Spawn Visualizer");
        window.minSize = new Vector2(760f, 460f);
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
        EditorGUILayout.LabelField("敵スポーン スケジュール可視化", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        targetSchedule = (SpawnScheduleSO)EditorGUILayout.ObjectField(
            "Spawn Schedule SO",
            targetSchedule,
            typeof(SpawnScheduleSO),
            false
        );
        totalSimulationTime = Mathf.Max(1f, EditorGUILayout.FloatField("シミュレーション時間 (秒)", totalSimulationTime));
        bucketStep = Mathf.Clamp(EditorGUILayout.FloatField("集計ステップ (秒)", bucketStep), 0.5f, totalSimulationTime);
        customBaseDurability = Mathf.Max(
            0f,
            EditorGUILayout.FloatField(
                new GUIContent("耐久力基準値 (0でEnemyDataSO準拠)", "0の場合は出現候補のEnemyDataSO.durability平均/基準値を使います。0より大きい値を入力するとその数値に対する倍率と想定耐久力を表示します。"),
                customBaseDurability
            )
        );

        if (GUILayout.Button("再計算", GUILayout.Height(24f)) || EditorGUI.EndChangeCheck())
        {
            Recalculate();
        }

        EditorGUILayout.Space(8f);

        if (targetSchedule == null)
        {
            EditorGUILayout.HelpBox("SpawnScheduleSO アセットを指定するか、Project ビューで選択してください。", MessageType.Info);
            return;
        }

        var soSerialized = new SerializedObject(targetSchedule);
        var enemyDatasProp = soSerialized.FindProperty("enemyDatas");
        var bossDataProp = soSerialized.FindProperty("bossData");
        var bossIntervalProp = soSerialized.FindProperty("bossSpawnInterval");
        var resetIntervalProp = soSerialized.FindProperty("spawnIntervalResetInterval");
        var resetDecrementProp = soSerialized.FindProperty("defaultSpawnIntervalDecrement");

        int enemyDataCount = enemyDatasProp != null ? enemyDatasProp.arraySize : 0;
        float bossInterval = bossIntervalProp != null ? Mathf.Max(0.1f, bossIntervalProp.floatValue) : 30f;
        float resetInterval = resetIntervalProp != null ? Mathf.Max(0.01f, resetIntervalProp.floatValue) : 60f;
        float resetDecrement = resetDecrementProp != null ? Mathf.Max(0f, resetDecrementProp.floatValue) : 0.5f;

        EnemyDataSO bossData = (bossDataProp != null) ? bossDataProp.objectReferenceValue as EnemyDataSO : null;
        string bossName = bossData != null ? bossData.name : "Boss (未設定)";

        if (enemyDataCount == 0)
        {
            EditorGUILayout.HelpBox("SpawnScheduleSO の enemyDatas が空です。敵データを設定してください。", MessageType.Warning);
            return;
        }

        DrawSummaryHeader(enemyDataCount, bossName, bossInterval, resetInterval, resetDecrement);
        EditorGUILayout.Space(6f);

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        DrawTimelineBars();
        EditorGUILayout.Space(10f);
        DrawDetailTable();
        EditorGUILayout.EndScrollView();
    }

    private void DrawSummaryHeader(
        int enemyDataCount,
        string bossName,
        float bossInterval,
        float resetInterval,
        float resetDecrement)
    {
        int totalEstimatedSpawns = 0;
        int bossCount = 0;
        int totalResets = 0;

        foreach (var r in results)
        {
            totalEstimatedSpawns += r.estimatedNormalSpawns;
            if (r.hasBossSpawn) bossCount++;
            if (r.hasResetInBucket) totalResets++;
        }

        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.LabelField(
                $"通常敵: {enemyDataCount}種 ｜ ボス: {bossName} (基準間隔: {bossInterval:0.#}s / 想定出現: {bossCount}回)",
                EditorStyles.label
            );
            EditorGUILayout.LabelField(
                $"周期リセット: {resetInterval:0.##}s ごと (基準間隔 -{resetDecrement:0.##}s / 期間内リセット: {totalResets}回) ｜ 想定通常スポーン総数: 約{totalEstimatedSpawns}体",
                EditorStyles.label
            );
        }
    }

    private void DrawTimelineBars()
    {
        EditorGUILayout.LabelField("時間帯別 出現数＆間隔 グラフ", EditorStyles.boldLabel);

        int maxSpawns = 1;
        foreach (var r in results)
        {
            if (r.estimatedNormalSpawns > maxSpawns)
            {
                maxSpawns = r.estimatedNormalSpawns;
            }
        }

        foreach (var r in results)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField($"{r.startTime,4:0.#}s - {r.endTime,4:0.#}s", GUILayout.Width(85f));

                float ratio = Mathf.Clamp01((float)r.estimatedNormalSpawns / maxSpawns);
                Rect barRect = GUILayoutUtility.GetRect(120f, 18f, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(barRect, new Color(0.18f, 0.18f, 0.18f, 1f));

                Color barColor = r.hasResetInBucket
                    ? new Color(0.2f, 0.72f, 0.55f, 1f)
                    : new Color(0.25f, 0.62f, 0.95f, 1f);

                Rect fillRect = new Rect(barRect.x, barRect.y, barRect.width * ratio, barRect.height);
                EditorGUI.DrawRect(fillRect, barColor);

                string resetTag = r.hasResetInBucket ? $" [RESET #{r.resetCountAtStart + 1}]" : string.Empty;
                string bossTag = r.hasBossSpawn ? " [BOSS]" : string.Empty;
                string label = $" 約{r.estimatedNormalSpawns}体 (間隔:{r.spawnIntervalAtStart:0.##}s / 候補:{r.candidates.Count}種){resetTag}{bossTag}";
                GUI.Label(barRect, label, EditorStyles.whiteMiniLabel);
            }
        }
    }

    private void DrawDetailTable()
    {
        EditorGUILayout.LabelField("詳細スケジュール内訳", EditorStyles.boldLabel);

        using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
        {
            GUILayout.Label("時間帯", GUILayout.Width(80f));
            GUILayout.Label("リセット", GUILayout.Width(65f));
            GUILayout.Label("間隔", GUILayout.Width(58f));
            GUILayout.Label("耐久倍率", GUILayout.Width(68f));
            GUILayout.Label("想定耐久", GUILayout.Width(68f));
            GUILayout.Label("推定数", GUILayout.Width(56f));
            GUILayout.Label("出現候補の敵 (アイコン / 名前 / 期待数)");
        }

        foreach (var r in results)
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField($"{r.startTime:0.#}〜{r.endTime:0.#}s", GUILayout.Width(80f));
                EditorGUILayout.LabelField(r.hasResetInBucket ? $"#{r.resetCountAtStart + 1}!" : $"#{r.resetCountAtStart}", GUILayout.Width(65f));
                EditorGUILayout.LabelField($"{r.spawnIntervalAtStart:0.##}s", GUILayout.Width(58f));
                EditorGUILayout.LabelField($"x{r.durabilityMultiplierAtStart:0.##}", GUILayout.Width(68f));
                EditorGUILayout.LabelField($"{r.representativeDurabilityAtStart:0.#}", GUILayout.Width(68f));
                EditorGUILayout.LabelField($"~{r.estimatedNormalSpawns}", GUILayout.Width(56f));

                using (new EditorGUILayout.VerticalScope())
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        foreach (var c in r.candidates)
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

                    if (r.hasBossSpawn)
                    {
                        EditorGUILayout.LabelField("★ この区間でボス出現予定", EditorStyles.boldLabel);
                    }
                }
            }
        }
    }

    private void Recalculate()
    {
        results.Clear();
        if (targetSchedule == null) return;

        var soSerialized = new SerializedObject(targetSchedule);
        var enemyDatasProp = soSerialized.FindProperty("enemyDatas");
        var bossIntervalProp = soSerialized.FindProperty("bossSpawnInterval");
        var resetIntervalProp = soSerialized.FindProperty("spawnIntervalResetInterval");

        int enemyDataCount = enemyDatasProp != null ? enemyDatasProp.arraySize : 0;
        float bossInterval = bossIntervalProp != null ? Mathf.Max(0.1f, bossIntervalProp.floatValue) : 30f;
        float resetInterval = resetIntervalProp != null ? Mathf.Max(0.01f, resetIntervalProp.floatValue) : 60f;

        if (enemyDataCount == 0) return;

        float microStep = Mathf.Clamp(Mathf.Min(0.1f, bucketStep * 0.1f), 0.02f, 0.5f);

        int bossSpawnedCount = 0;
        float nextBossTime = bossInterval;
        int prevResetCount = Mathf.FloorToInt(0f / resetInterval);

        for (float bucketStart = 0f; bucketStart < totalSimulationTime - 0.0001f; bucketStart += bucketStep)
        {
            float bucketEnd = Mathf.Min(bucketStart + bucketStep, totalSimulationTime);

            float intervalAtStart = targetSchedule.GetSpawnInterval(bucketStart);
            int resetCountAtStart = Mathf.FloorToInt(bucketStart / resetInterval);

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
            float durabilityMultiplier = baseDurForCalc > 0f
                ? incrementedDurability / baseDurForCalc
                : 1f;

            float accumulatedForSpawn = 0f;
            int spawnsInBucket = 0;
            bool bossInBucket = false;
            bool resetInBucket = false;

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

                if (currentElapsed > nextBossTime)
                {
                    bossInBucket = true;
                    bossSpawnedCount++;
                    nextBossTime = bossInterval * (bossSpawnedCount + 1);
                }

                float currentInterval = targetSchedule.GetSpawnInterval(currentElapsed);
                accumulatedForSpawn += dt;
                if (accumulatedForSpawn >= currentInterval)
                {
                    spawnsInBucket++;
                    accumulatedForSpawn -= currentInterval;
                }
            }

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

            results.Add(new TimeBucketResult
            {
                startTime = bucketStart,
                endTime = bucketEnd,
                resetCountAtStart = resetCountAtStart,
                hasResetInBucket = resetInBucket,
                spawnIntervalAtStart = intervalAtStart,
                durabilityMultiplierAtStart = durabilityMultiplier,
                representativeDurabilityAtStart = incrementedDurability,
                estimatedNormalSpawns = spawnsInBucket,
                maxEnemyIndexInclusive = maxIndex,
                candidates = candidateInfos,
                hasBossSpawn = bossInBucket
            });
        }
    }
}
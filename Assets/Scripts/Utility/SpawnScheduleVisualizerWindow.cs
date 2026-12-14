#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SpawnScheduleVisualizerWindow : EditorWindow
{
    private SpawnScheduleSO targetSchedule;
    private float totalSimulationTime = 180f;        // 可視化する合計時間（秒）
    private float bucketStep = 10f;                  // 集計する時間刻み（秒）
    private float customBaseDurability = 0f;         // 0なら候補EnemyDataSOのdurabilityを使用、0より大きければ固定基準値を使用
    private float assumedKillTime = 2f;

    private Vector2 scrollPos;
    private readonly List<TimeBucketResult> results = new List<TimeBucketResult>();

    private struct CandidateInfo
    {
        public string name;
        public Sprite sprite;
        public float baseDurability;
        public float expectedSpawnsInBucket;
    }

    private struct ExpectedKill
    {
        public float time;
        public float count;
        public float score;
        public Dictionary<MovementType, float> typeProbabilities;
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
        public float expectedKills;
        public float expectedScore;
        public int cumulativeScraps;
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
        assumedKillTime = Mathf.Max(0f, EditorGUILayout.FloatField(
            new GUIContent("想定撃破時間 (秒)", "通常敵の出現から撃破までの時間。敵の制限時間以上の場合は撃破できないと仮定します。"),
            assumedKillTime
        ));

        bool recalculate = GUILayout.Button("再計算", GUILayout.Height(24f));
        if (EditorGUI.EndChangeCheck() || recalculate)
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

        for (int i = 0; i < enemyDataCount; i++)
        {
            if (enemyDatasProp.GetArrayElementAtIndex(i).objectReferenceValue == null)
            {
                EditorGUILayout.HelpBox($"敵データ {i} が未設定です。", MessageType.Warning);
                return;
            }
        }

        DrawSummaryHeader(enemyDataCount, bossName, bossInterval, resetInterval, resetDecrement);
        EditorGUILayout.HelpBox(
            "通常敵を想定撃破時間で倒す概算です。制限時間以内に倒せない敵、ボス・召喚敵のスコア、ボス戦中のスポーン停止、ゲームオーバーは考慮しません。スクラップは撃破した移動タイプ数と合計スコアの期待値を丸めて算出します。",
            MessageType.Info
        );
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
        float totalKills = 0f;
        float totalScore = 0f;
        int totalScraps = 0;

        foreach (var r in results)
        {
            totalEstimatedSpawns += r.estimatedNormalSpawns;
            if (r.hasBossSpawn) bossCount++;
            if (r.hasResetInBucket) totalResets++;
            totalKills += r.expectedKills;
            totalScore += r.expectedScore;
            totalScraps = r.cumulativeScraps;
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
            float averageScore = totalKills > 0f ? totalScore / totalKills : 0f;
            EditorGUILayout.LabelField(
                $"想定撃破: 約{totalKills:0.#}体 ｜ 平均スコア: {averageScore:0.#}点/体 ｜ 合計スコア: 約{totalScore:0}点 ｜ 獲得スクラップ: 約{totalScraps}",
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
            GUILayout.Label("平均点", GUILayout.Width(55f));
            GUILayout.Label("累計Scrap", GUILayout.Width(75f));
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
                float averageScore = r.expectedKills > 0f ? r.expectedScore / r.expectedKills : 0f;
                EditorGUILayout.LabelField($"{averageScore:0.#}", GUILayout.Width(55f));
                EditorGUILayout.LabelField($"~{r.cumulativeScraps}", GUILayout.Width(75f));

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

        var enemyData = new EnemyDataSO[enemyDataCount];
        for (int i = 0; i < enemyDataCount; i++)
        {
            enemyData[i] = enemyDatasProp.GetArrayElementAtIndex(i).objectReferenceValue as EnemyDataSO;
            if (enemyData[i] == null) return;
        }

        float microStep = Mathf.Clamp(Mathf.Min(0.1f, bucketStep * 0.1f), 0.02f, 0.5f);

        int bossSpawnedCount = 0;
        float nextBossTime = bossInterval;
        int prevResetCount = Mathf.FloorToInt(0f / resetInterval);
        float accumulatedForSpawn = 0f;
        float cumulativeScore = 0f;
        var probabilityTypeNotKilled = new Dictionary<MovementType, float>();
        var pendingKills = new List<ExpectedKill>();
        int nextKillIndex = 0;

        for (float bucketStart = 0f; bucketStart < totalSimulationTime - 0.0001f; bucketStart += bucketStep)
        {
            float bucketEnd = Mathf.Min(bucketStart + bucketStep, totalSimulationTime);

            float intervalAtStart = targetSchedule.GetSpawnInterval(bucketStart);
            int resetCountAtStart = Mathf.FloorToInt(bucketStart / resetInterval);

            targetSchedule.AddCheckEnemy(out int addedEnemyCount, bucketStart);
            int maxIndex = addedEnemyCount % enemyDataCount;

            float durabilitySum = 0f;

            for (int i = 0; i <= maxIndex && i < enemyDataCount; i++)
            {
                durabilitySum += enemyData[i].durability;
            }

            float baseDurForCalc = customBaseDurability > 0f
                ? customBaseDurability
                : durabilitySum / (maxIndex + 1);

            float incrementedDurability = targetSchedule.GetIncrementedDurability(baseDurForCalc, bucketStart);
            float durabilityMultiplier = baseDurForCalc > 0f
                ? incrementedDurability / baseDurForCalc
                : 1f;

            int spawnsInBucket = 0;
            float killsInBucket = 0f;
            float scoreInBucket = 0f;
            var expectedCandidateSpawns = new float[enemyDataCount];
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
                    accumulatedForSpawn = 0f;

                    targetSchedule.AddCheckEnemy(out int currentEnemyCount, currentElapsed);
                    int currentMaxIndex = currentEnemyCount % enemyDataCount;
                    float probability = 1f / (currentMaxIndex + 1);
                    var typeProbabilities = new Dictionary<MovementType, float>();
                    float expectedKills = 0f;
                    float expectedScore = 0f;
                    for (int i = 0; i <= currentMaxIndex; i++)
                    {
                        EnemyDataSO enemy = enemyData[i];
                        expectedCandidateSpawns[i] += probability;
                        if (assumedKillTime >= enemy.duration) continue;

                        expectedKills += probability;
                        float remaining = Mathf.CeilToInt(enemy.duration - assumedKillTime);
                        expectedScore += probability * ScoreCalculator.ScoreByDuration(enemy.duration, remaining);
                        if (!typeProbabilities.ContainsKey(enemy.movetype)) typeProbabilities[enemy.movetype] = 0f;
                        typeProbabilities[enemy.movetype] += probability;
                    }

                    pendingKills.Add(new ExpectedKill
                    {
                        time = currentElapsed + assumedKillTime,
                        count = expectedKills,
                        score = expectedScore,
                        typeProbabilities = typeProbabilities
                    });
                }

                while (nextKillIndex < pendingKills.Count && pendingKills[nextKillIndex].time <= currentElapsed)
                {
                    ExpectedKill killed = pendingKills[nextKillIndex++];
                    killsInBucket += killed.count;
                    scoreInBucket += killed.score;
                    foreach (var typeProbability in killed.typeProbabilities)
                    {
                        if (!probabilityTypeNotKilled.ContainsKey(typeProbability.Key))
                            probabilityTypeNotKilled[typeProbability.Key] = 1f;
                        probabilityTypeNotKilled[typeProbability.Key] *= 1f - typeProbability.Value;
                    }
                }
            }

            cumulativeScore += scoreInBucket;
            float expectedTypes = 0f;
            foreach (float probabilityNotKilled in probabilityTypeNotKilled.Values)
                expectedTypes += 1f - probabilityNotKilled;
            int cumulativeScraps = ScrapResource.CalculateGetScrapsByResultScore(
                Mathf.RoundToInt(expectedTypes), Mathf.RoundToInt(cumulativeScore), ResultData.ScrapsPerScore);

            var candidateInfos = new List<CandidateInfo>();
            for (int i = 0; i < enemyDataCount; i++)
            {
                if (i > maxIndex && expectedCandidateSpawns[i] == 0f) continue;
                candidateInfos.Add(new CandidateInfo
                {
                    name = enemyData[i].name,
                    sprite = enemyData[i].sprite,
                    baseDurability = enemyData[i].durability,
                    expectedSpawnsInBucket = expectedCandidateSpawns[i]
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
                hasBossSpawn = bossInBucket,
                expectedKills = killsInBucket,
                expectedScore = scoreInBucket,
                cumulativeScraps = cumulativeScraps
            });
        }
    }
}
#endif
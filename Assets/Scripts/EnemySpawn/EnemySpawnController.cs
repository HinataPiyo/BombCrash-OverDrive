using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class EnemySpawnController : MonoBehaviour
{
    public static EnemySpawnController I { get; private set; }
    [SerializeField] Transform enemySpawnArea;
    [SerializeField] EnemyDataSO[] enemyDatas;
    public Area SpawnArea { get; private set; }

    public class Area
    {
        public float minX , maxX;
        public float minY, maxY;
        public Area(Transform area)
        {
            float y = area.localScale.y / 2;
            float x = area.localScale.x / 2;
            float offsetX = area.position.x;
            float offsetY = area.position.y;
            minX = offsetX - x; maxX = offsetX + x;
            minY = offsetY - y; maxY = offsetY + y;
        }
    }
    

    List<EnemyController> spawnedEnemies = new List<EnemyController>();

    void Awake()
    {
        if(I == null) I = this;

        SpawnArea = new Area(enemySpawnArea);
    }

    void Start()
    {
        for(int i = 0; i < 3; i++) SpawnEnemy();
    }


    void Update()
    {
        // Update処理は一元管理する（後ろから走査することでRemoveAt後のインデックス補正が不要）
        for(int i = spawnedEnemies.Count - 1; i >= 0; i--)
        {
            EnemyController enemy = spawnedEnemies[i];
            if (enemy == null)
            {
                spawnedEnemies.RemoveAt(i);
                continue;
            }

            enemy.DeltaTimeUpdate(Time.deltaTime);

            if (enemy.IsTimeUp)
            {
                // 時間切れの敵をリストから削除する
                spawnedEnemies.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// 敵を生成する
    /// </summary>
    void SpawnEnemy()
    {
        Vector2 spawnPos = new Vector2(Random.Range(SpawnArea.minX,SpawnArea.maxX), Random.Range(SpawnArea.minY, SpawnArea.maxY));
        int randomIndex = Random.Range(0, enemyDatas.Length);
        GameObject obj = Instantiate(enemyDatas[randomIndex].enemyBasePrefab, spawnPos, Quaternion.identity);
        EnemyController ctrl = obj.GetComponent<EnemyController>();
        ctrl.Initialize(enemyDatas[randomIndex], spawnedEnemies.Count); // ソートオーダーは生成順にする
        spawnedEnemies.Add(ctrl);
    }
}
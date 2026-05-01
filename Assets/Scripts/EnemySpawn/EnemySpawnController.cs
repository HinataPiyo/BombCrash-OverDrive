using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnController : MonoBehaviour
{
    [SerializeField] Transform enemySpawnArea;
    [SerializeField] EnemyDataSO[] enemyDatas;
    float minX, maxX;
    float minY, maxY;

    List<EnemyController> spawnedEnemies = new List<EnemyController>();


    void Awake()
    {
        float y = enemySpawnArea.localScale.y / 2;
        float x = enemySpawnArea.localScale.x / 2;
        float offsetX = enemySpawnArea.position.x;
        float offsetY = enemySpawnArea.position.y;
        minX = offsetX - x; maxX = offsetX + x;
        minY = offsetY - y; maxY = offsetY + y;
    }

    void Start()
    {
        for(int i = 0; i < 100; i++) SpawnEnemy();
    }


    void Update()
    {
        // Update処理は一元管理する
        spawnedEnemies.ForEach(enemy => enemy.DeltaTimeUpdate(Time.deltaTime));
    }

    /// <summary>
    /// 敵を生成する
    /// </summary>
    void SpawnEnemy()
    {
        Vector2 spawnPos = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
        GameObject obj = Instantiate(enemyDatas[0].enemyBasePrefab, spawnPos, Quaternion.identity);
        EnemyController ctrl = obj.GetComponent<EnemyController>();
        ctrl.Initialize(enemyDatas[0]);
        spawnedEnemies.Add(ctrl);
    }
}
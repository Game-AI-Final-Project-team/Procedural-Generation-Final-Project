using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject [] enemies;
    [SerializeField] float spawnTimer;
    [SerializeField] int maxEnemiesAtOnce;
    [SerializeField] int maxEnemiesTotal;
    private int enemiesSpawned = 0;
    [SerializeField] float pointsAllocated;
    private float pointsCurrentlyAllocated = 0;
    [Tooltip("This determines how many points an enemy can vary away from Points Allocated / Max Enemies.")]
    [SerializeField] float randomPointVariance;
    [HideInInspector] public GameObject[] spawnPositions;

	[Header("References")]
	[SerializeField] Transform player;
    [SerializeField] WFCRegionGeneration regionGeneration;
    [SerializeField] List<EnemyTypeData> enemyTypeData;

	private void Start()
    {
        spawnPositions = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; ++i)
        {
            spawnPositions[i] = transform.GetChild(i).gameObject;
        }
        SpawnEnemy();
    }

    public int CheckEnemies()
    {
        int numEnemies = 0;
        GameObject[] activeEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in activeEnemies)
            numEnemies++;
        Debug.Log(numEnemies + " this many enemies");
        return numEnemies;
    }

    public void SpawnEnemy()
    {
        if(CheckEnemies() < maxEnemiesAtOnce)
        {
            int i = Random.Range(0, enemies.Length);
            int j = Random.Range(0, spawnPositions.Length);
            Vector3 pos = spawnPositions[j].transform.position;

            EnemyMovementScript eScript = Instantiate(enemies[i], spawnPositions[j].transform.position, Quaternion.identity).GetComponent<EnemyMovementScript>();
            eScript.gameObject.name = $"Enemy{enemiesSpawned + 1}";

            float pointsForEnemy = pointsAllocated / maxEnemiesTotal;
            pointsForEnemy += Random.Range(-randomPointVariance, randomPointVariance);
            pointsForEnemy = Mathf.Clamp(pointsForEnemy, EnemyStatManager.StatCount, pointsAllocated - (pointsCurrentlyAllocated + (maxEnemiesTotal - enemiesSpawned) * EnemyStatManager.StatCount));

            enemiesSpawned++;
            if (enemiesSpawned == maxEnemiesTotal)
            {
                pointsForEnemy = pointsAllocated - pointsCurrentlyAllocated;
            }

            pointsCurrentlyAllocated += pointsForEnemy;

            if (regionGeneration.TryGetTileAt(pos, out int tile))
            {
                eScript.Init(player, pointsForEnemy, enemyTypeData[tile]);
            }
            else
            {
                eScript.Init(player, pointsForEnemy, enemyTypeData[0]);
            }

        }
        if (enemiesSpawned >= maxEnemiesTotal) return;
        StartCoroutine(SpawnTime());
    }    

    [ContextMenu("Spawn Debug Enemy")]
    public void SpawnDebugEnemy()
    {
        Vector3 position = player.transform.position;
        EnemyMovementScript eScript = Instantiate(enemies[0], position, Quaternion.identity).GetComponent<EnemyMovementScript>();
        eScript.gameObject.name = $"Debug Enemy";

        float pointsForEnemy = 100;

        if (regionGeneration.TryGetTileAt(position, out int tile))
        {
            eScript.Init(player, pointsForEnemy, enemyTypeData[tile]);
        }
        else
        {
            eScript.Init(player, pointsForEnemy, enemyTypeData[0]);
        }
    
        eScript.enemyStats.PrintStats();
    }

    IEnumerator SpawnTime()
    {
        yield return new WaitForSeconds(spawnTimer);
        SpawnEnemy();
    }
}

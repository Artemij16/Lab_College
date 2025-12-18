using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int numberOfEnemiesToSpawn = 3;
    public float minSpawnRadius = 5f;
    public float maxSpawnRadius = 15f;

    [Header("Joint Trigger Settings")]
    public GameObject targetObjectWithJoint;
    private bool hasTriggered = false;

    void Update()
    {
        if (!hasTriggered && targetObjectWithJoint != null)
        {
            FixedJoint joint = targetObjectWithJoint.GetComponent<FixedJoint>();

            if (joint == null)
            {
                TriggerEnemySpawn();
            }
        }
    }

    private void TriggerEnemySpawn()
    {
        SpawnEnemiesNow();
        hasTriggered = true;
    }

    public void SpawnEnemiesNow()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("Помилка: Префаб ворога не заданий у EnemySpawner.");
            return;
        }

        Debug.Log($"Подія! Створення {numberOfEnemiesToSpawn} ворогів з префабу: {enemyPrefab.name}");

        for (int i = 0; i < numberOfEnemiesToSpawn; i++)
        {
            Vector3 randomDirection = Random.insideUnitSphere * Random.Range(minSpawnRadius, maxSpawnRadius);

            Vector3 spawnPosition = transform.position + new Vector3(randomDirection.x, 0f, randomDirection.z);

            GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            newEnemy.name = $"Enemy_{i + 1}_Spawned";
            newEnemy.transform.SetParent(this.transform);
        }
    }
}
using UnityEngine;

public class TileObstacleSpawner : MonoBehaviour
{
    [Header("Obstáculos")]
    public GameObject[] obstacles;

    [Header("PowerUps")]
    public GameObject[] powerUps;

    [Header("Configuración")]
    public int obstaclesToSpawn = 3;

    public int powerUpsToSpawn = 2;

    public float laneDistance = 3f;

    public float minZ = 5f;
    public float maxZ = 25f;

    void Start()
    {
        SpawnObstacles();

        SpawnPowerUps();
    }

    void SpawnObstacles()
    {
        for (int i = 0; i < obstaclesToSpawn; i++)
        {
            int lane = Random.Range(0, 3);

            float laneX = (lane - 1) * laneDistance;

            float randomZ = Random.Range(minZ, maxZ);

            Vector3 spawnPos =
                transform.position +
                new Vector3(laneX, 0.5f, randomZ);

            GameObject obstaclePrefab =
                obstacles[Random.Range(0, obstacles.Length)];

            GameObject spawnedObstacle = Instantiate(
                obstaclePrefab,
                spawnPos,
                obstaclePrefab.transform.rotation,
                transform
            );

            spawnedObstacle.tag = "Vidrio";

            // Collider
            if (spawnedObstacle.GetComponent<SphereCollider>() == null)
            {
                SphereCollider col =
                    spawnedObstacle.AddComponent<SphereCollider>();

                col.isTrigger = false;

                col.radius = 0.5f;
            }
        }
    }

    void SpawnPowerUps()
    {
        for (int i = 0; i < powerUpsToSpawn; i++)
        {
            // Probabilidad de spawn
            int chance = Random.Range(0, 100);

            // Solo 40% probabilidad
            if (chance > 40)
                continue;

            int lane = Random.Range(0, 3);

            float laneX = (lane - 1) * laneDistance;

            float randomZ = Random.Range(minZ, maxZ);

            Vector3 spawnPos =
                transform.position +
                new Vector3(laneX, 1f, randomZ);

            GameObject powerPrefab =
                powerUps[Random.Range(0, powerUps.Length)];

            GameObject spawnedPower = Instantiate(
                powerPrefab,
                spawnPos,
                Quaternion.identity,
                transform
            );

            // Trigger collider
            SphereCollider col =
                spawnedPower.GetComponent<SphereCollider>();

            if (col == null)
            {
                col = spawnedPower.AddComponent<SphereCollider>();
            }

            col.isTrigger = true;

            col.radius = 1f;
        }
    }
}
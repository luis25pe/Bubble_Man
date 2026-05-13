using System.Collections.Generic;
using UnityEngine;

public class InfiniteGround : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;
    public GameObject tilePrefab;

    [Header("Configuración")]
    public int tilesVisible = 5;
    public float tileLength = 30f;

    private float spawnZ = 0f;

    private List<GameObject> spawnedTiles = new List<GameObject>();

    void Start()
    {
        // Generar tiles iniciales
        for (int i = 0; i < tilesVisible; i++)
        {
            SpawnTile();
        }
    }

void Update()
{
    // Distancia para generar antes
    float safeZone = 50f;

    if (player.position.z + safeZone > spawnZ - tileLength)
    {
        SpawnTile();

        RemoveOldTile();
    }
}

    void SpawnTile()
    {
        GameObject tile = Instantiate(
            tilePrefab,
            Vector3.forward * spawnZ,
            Quaternion.identity
        );

        spawnedTiles.Add(tile);

        spawnZ += tileLength;
    }

    void RemoveOldTile()
    {
        if (spawnedTiles.Count > tilesVisible)
        {
            Destroy(spawnedTiles[0]);

            spawnedTiles.RemoveAt(0);
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

public class TileObstacleSpawner : MonoBehaviour
{
    // ─────────────────────────────────────────────
    // TIPOS Y ESTRUCTURAS
    // ─────────────────────────────────────────────

    public enum Lane { Left = 0, Center = 1, Right = 2 }

    [System.Serializable]
    public struct ObstaclePattern
    {
        public Lane[] blockedLanes;
        public float  zOffset;
    }

    // ─────────────────────────────────────────────
    // INSPECTOR
    // ─────────────────────────────────────────────

    [Header("Prefabs")]
    public GameObject[] obstaclePrefabs;
    public GameObject[] powerUpPrefabs;

    [Header("Configuración de Carriles")]
    public float laneDistance   = 3f;
    public float obstacleHeight = 0.5f;
    public float powerUpHeight  = 1.2f;

    [Header("Zona de spawn (Z local)")]
    public float minZ = 6f;
    public float maxZ = 26f;

    [Header("Dificultad")]
    [Range(0f, 1f)]
    public float difficulty = 0f;

    [Header("Power-Ups")]
    [Range(0f, 1f)]
    public float powerUpChance = 0.35f;

    [Header("Aleatoriedad Power-Ups")]
    [Tooltip("Cuántos power-ups intentar spawnear por tile (mínimo)")]
    public int minPowerUpAttempts = 1;
    [Tooltip("Cuántos power-ups intentar spawnear por tile (máximo)")]
    public int maxPowerUpAttempts = 3;
    [Tooltip("Separación mínima en Z entre power-ups")]
    public float minPowerUpZSpread = 4f;

    // ─────────────────────────────────────────────
    // PATRONES PREDEFINIDOS
    // ─────────────────────────────────────────────

    private static readonly ObstaclePattern[][] PatternsByDifficulty =
    {
        new[]
        {
            new ObstaclePattern { blockedLanes = new[]{ Lane.Left   }, zOffset = 0f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Center }, zOffset = 0f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Right  }, zOffset = 0f },
        },
        new[]
        {
            new ObstaclePattern { blockedLanes = new[]{ Lane.Left,   Lane.Center }, zOffset = 0f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Center, Lane.Right  }, zOffset = 0f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Left,   Lane.Right  }, zOffset = 0f },
        },
        new[]
        {
            new ObstaclePattern { blockedLanes = new[]{ Lane.Left             }, zOffset = 0f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Center           }, zOffset = 4f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Right            }, zOffset = 8f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Left, Lane.Right }, zOffset = 0f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Center           }, zOffset = 4f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Center           }, zOffset = 0f },
            new ObstaclePattern { blockedLanes = new[]{ Lane.Left, Lane.Right }, zOffset = 4f },
        },
    };

    // ─────────────────────────────────────────────
    // ESTADO INTERNO
    // ─────────────────────────────────────────────

    private readonly HashSet<(Lane lane, int zSlot)> _occupiedSlots
        = new HashSet<(Lane, int)>();

    // Guarda la última Z usada para power-ups (para garantizar separación)
    private readonly List<float> _spawnedPowerUpZs = new List<float>();

    private const float ZSlotSize = 2f;

    // ─────────────────────────────────────────────
    // UNITY
    // ─────────────────────────────────────────────

    void Start()
    {
        ConfigureDifficulty();

        _occupiedSlots.Clear();
        _spawnedPowerUpZs.Clear();

        SpawnPatterns();
        SpawnPowerUps();
    }

    void ConfigureDifficulty()
{
    switch (GameManager.Instance.currentLevel)
    {
        case 1:

            difficulty = 0f;

            laneDistance = 2f;

            break;

        case 2:

            difficulty = 0.5f;

            laneDistance = 2.2f;

            break;

        case 3:

            difficulty = 1f;

            laneDistance = 2.5f;

            break;
    }

    // Modo infinito
    if (GameManager.Instance.infiniteMode)
    {
        difficulty = 1f;
    }
}

    // ─────────────────────────────────────────────
    // OBSTÁCULOS
    // ─────────────────────────────────────────────

    void SpawnPatterns()
    {
        int groupCount = Mathf.RoundToInt(Mathf.Lerp(1f, 3f, difficulty));
        float baseZ    = minZ;

        for (int g = 0; g < groupCount; g++)
        {
            int bankIndex = Mathf.Min(
                Mathf.FloorToInt(difficulty * PatternsByDifficulty.Length),
                PatternsByDifficulty.Length - 1
            );
            ObstaclePattern[] bank = PatternsByDifficulty[bankIndex];
            ObstaclePattern pattern = bank[Random.Range(0, bank.Length)];

            float groupZ = baseZ + Random.Range(0f, (maxZ - minZ) / groupCount);

            if (!HasFreeLane(pattern))
            {
                pattern = new ObstaclePattern
                {
                    blockedLanes = new[] { (Lane)Random.Range(0, 3) },
                    zOffset      = pattern.zOffset
                };
            }

            foreach (Lane lane in pattern.blockedLanes)
            {
                float spawnZ = Mathf.Min(groupZ + pattern.zOffset, maxZ);
                SpawnObstacleAt(lane, spawnZ);
            }

            baseZ += (maxZ - minZ) / groupCount;
        }
    }

    void SpawnObstacleAt(Lane lane, float worldZ)
    {
        int zSlot = Mathf.RoundToInt(worldZ / ZSlotSize);
        if (_occupiedSlots.Contains((lane, zSlot))) return;
        _occupiedSlots.Add((lane, zSlot));

        Vector3    pos     = LaneToWorld(lane, worldZ, obstacleHeight);
        GameObject prefab  = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        GameObject spawned = Instantiate(prefab, pos, prefab.transform.rotation, transform);

        spawned.tag = "Vidrio";

        if (spawned.GetComponent<SphereCollider>() == null)
        {
            var col       = spawned.AddComponent<SphereCollider>();
            col.isTrigger = false;
            col.radius    = 0.5f;
        }
    }

    // ─────────────────────────────────────────────
    // POWER-UPS (lógica nueva)
    // ─────────────────────────────────────────────

    void SpawnPowerUps()
    {
        if (powerUpPrefabs == null || powerUpPrefabs.Length == 0) return;

        // Número de intentos aleatorio por tile
        int attempts = Random.Range(minPowerUpAttempts, maxPowerUpAttempts + 1);

        // Pool de carriles barajado para no repetir el mismo orden
        List<Lane> lanePool = ShuffledLanes();
        int laneIndex = 0;

        for (int i = 0; i < attempts; i++)
        {
            // Probabilidad ajustada por dificultad
            float chance = Mathf.Lerp(powerUpChance, powerUpChance * 1.5f, difficulty);
            if (Random.value > chance) continue;

            // Elige una Z que esté suficientemente separada de las anteriores
            float zPos;
            if (!TryGetSpreadZ(out zPos)) continue;

            // Avanza el pool de carriles (cíclico y barajado)
            if (laneIndex >= lanePool.Count)
            {
                lanePool  = ShuffledLanes();
                laneIndex = 0;
            }
            Lane lane = lanePool[laneIndex];
            laneIndex++;

            // Si ese carril+Z está ocupado por un obstáculo, busca otro libre
            int zSlot = Mathf.RoundToInt(zPos / ZSlotSize);
            if (_occupiedSlots.Contains((lane, zSlot)))
            {
                Lane? freeLane = FindFreeLaneAt(zSlot, lane);
                if (freeLane == null) continue;   // Todo ocupado en esa Z, saltar
                lane = freeLane.Value;
            }

            // Registra la Z usada para mantener separación
            _spawnedPowerUpZs.Add(zPos);

            SpawnPowerUpAt(lane, zPos);
        }
    }

    void SpawnPowerUpAt(Lane lane, float worldZ)
    {
        Vector3    pos     = LaneToWorld(lane, worldZ, powerUpHeight);
        GameObject prefab  = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
        GameObject spawned = Instantiate(prefab, pos, Quaternion.identity, transform);

        // Trigger collider
        SphereCollider col = spawned.GetComponent<SphereCollider>()
                          ?? spawned.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius    = 1f;

        // Animación: flotación + rotación sobre su propio eje Y
        var anim       = spawned.AddComponent<PowerUpAnimation>();
        anim.floatAxis = Vector3.up;
        anim.spinAxis  = Vector3.up;                      // gira sobre Y (como moneda vertical)
        anim.spinSpeed = Random.Range(90f, 180f);         // velocidad aleatoria
        anim.floatAmp  = Random.Range(0.15f, 0.3f);      // amplitud de flotación aleatoria
        anim.floatFreq = Random.Range(1.5f, 2.5f);       // frecuencia aleatoria
    }

    // ─────────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────────

    /// <summary>
    /// Intenta encontrar una Z que respete la separación mínima entre power-ups.
    /// Hace hasta 8 intentos antes de rendirse.
    /// </summary>
    bool TryGetSpreadZ(out float z)
    {
        const int maxTries = 8;
        for (int t = 0; t < maxTries; t++)
        {
            float candidate = Random.Range(minZ, maxZ);
            bool tooClose   = false;

            foreach (float usedZ in _spawnedPowerUpZs)
            {
                if (Mathf.Abs(candidate - usedZ) < minPowerUpZSpread)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose)
            {
                z = candidate;
                return true;
            }
        }
        z = 0f;
        return false;
    }

    /// <summary>Devuelve una lista con los 3 carriles en orden aleatorio.</summary>
    List<Lane> ShuffledLanes()
    {
        var lanes = new List<Lane> { Lane.Left, Lane.Center, Lane.Right };
        for (int i = lanes.Count - 1; i > 0; i--)
        {
            int j     = Random.Range(0, i + 1);
            Lane tmp  = lanes[i];
            lanes[i]  = lanes[j];
            lanes[j]  = tmp;
        }
        return lanes;
    }

    /// <summary>Busca un carril libre en un zSlot dado, excluyendo el preferido.</summary>
    Lane? FindFreeLaneAt(int zSlot, Lane exclude)
    {
        var candidates = new List<Lane>();
        foreach (Lane l in System.Enum.GetValues(typeof(Lane)))
            if (l != exclude && !_occupiedSlots.Contains((l, zSlot)))
                candidates.Add(l);

        if (candidates.Count == 0) return null;
        return candidates[Random.Range(0, candidates.Count)];
    }

    Vector3 LaneToWorld(Lane lane, float localZ, float height)
    {
        float x = ((int)lane - 1) * laneDistance;
        return transform.position + new Vector3(x, height, localZ);
    }

    bool HasFreeLane(ObstaclePattern pattern)
    {
        var blocked = new HashSet<Lane>(pattern.blockedLanes);
        foreach (Lane l in System.Enum.GetValues(typeof(Lane)))
            if (!blocked.Contains(l)) return true;
        return false;
    }

    List<Lane> GetFreeLanes(float z)
    {
        int zSlot  = Mathf.RoundToInt(z / ZSlotSize);
        var result = new List<Lane>();
        foreach (Lane l in System.Enum.GetValues(typeof(Lane)))
            if (!_occupiedSlots.Contains((l, zSlot)))
                result.Add(l);
        return result;
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// ANIMACIÓN DE POWER-UP: flotación + rotación sobre su propio eje
// ─────────────────────────────────────────────────────────────────────────────

public class PowerUpAnimation : MonoBehaviour
{
    [HideInInspector] public Vector3 floatAxis  = Vector3.up;
    [HideInInspector] public Vector3 spinAxis   = Vector3.up;
    [HideInInspector] public float   spinSpeed  = 120f;   // grados/segundo
    [HideInInspector] public float   floatAmp   = 0.2f;   // metros
    [HideInInspector] public float   floatFreq  = 2f;     // Hz

    private Vector3 _origin;
    private float   _phase;

    void Start()
    {
        _origin = transform.position;
        _phase  = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        // Flotación sinusoidal
        float offset      = Mathf.Sin(Time.time * floatFreq + _phase) * floatAmp;
        transform.position = _origin + floatAxis * offset;

        // Rotación continua sobre el eje propio (moneda girando)
        transform.Rotate(spinAxis, spinSpeed * Time.deltaTime, Space.Self);
    }
}
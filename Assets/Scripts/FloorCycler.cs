using UnityEngine;

public class FloorCycler : MonoBehaviour
{
    [Header("Configuración del piso")]
    public Transform[] tiles;          // Arrastra tus cubos aquí en el Inspector
    public Transform player;           // El transform del jugador
    public float tileLength = 18f;     // Longitud de cada cubo en Z
    public float speed = 8f;           // Velocidad del piso (debe coincidir con la del jugador)
    public float recycleOffset = 5f;   // Qué tan atrás del jugador se recicla

    void Update()
    {
        foreach (Transform tile in tiles)
        {
            // Mover cada tile hacia el jugador (o mover el mundo)
            tile.Translate(Vector3.back * speed * Time.deltaTime);

            // Si el tile quedó muy atrás del jugador, lo mandamos al frente
            if (tile.position.z < player.position.z - recycleOffset)
            {
                // Encontrar el tile más adelante para posicionarse después de él
                float furthestZ = GetFurthestZ();
                tile.position = new Vector3(tile.position.x, tile.position.y, furthestZ + tileLength);
            }
        }
    }

    float GetFurthestZ()
    {
        float max = float.MinValue;
        foreach (Transform tile in tiles)
            if (tile.position.z > max) max = tile.position.z;
        return max;
    }
}
using UnityEngine;

public class LevelVisuals : MonoBehaviour
{
    [Header("Floor")]
    public Material level1Floor;
    public Material level2Floor;
    public Material level3Floor;

    [Header("Walls")]
    public Material level1Walls;
    public Material level2Walls;
    public Material level3Walls;

    private Renderer floorRenderer;

    private Renderer leftWallRenderer;

    private Renderer rightWallRenderer;

    void Start()
    {
        // Buscar objetos hijos
        floorRenderer =
            transform.Find("Floor")
            .GetComponent<Renderer>();

        leftWallRenderer =
            transform.Find("LeftWall")
            .GetComponent<Renderer>();

        rightWallRenderer =
            transform.Find("RightWall")
            .GetComponent<Renderer>();

        ApplyLevelMaterials();
    }

    void ApplyLevelMaterials()
    {
        if (GameManager.Instance == null)
            return;

        switch (GameManager.Instance.currentLevel)
        {
            case 1:

                SetMaterials(
                    level1Floor,
                    level1Walls
                );

                break;

            case 2:

                SetMaterials(
                    level2Floor,
                    level2Walls
                );

                break;

            case 3:

                SetMaterials(
                    level3Floor,
                    level3Walls
                );

                break;
        }

        // Infinito usa nivel 3
        if (GameManager.Instance.infiniteMode)
        {
            SetMaterials(
                level3Floor,
                level3Walls
            );
        }
    }

    void SetMaterials(
        Material floorMat,
        Material wallMat
    )
    {
        if (floorRenderer != null)
            floorRenderer.material = floorMat;

        if (leftWallRenderer != null)
            leftWallRenderer.material = wallMat;

        if (rightWallRenderer != null)
            rightWallRenderer.material = wallMat;
    }
}
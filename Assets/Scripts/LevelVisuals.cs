using UnityEngine;

public class LevelVisuals : MonoBehaviour
{
    public Material level1Material;
    public Material level2Material;
    public Material level3Material;

    private Renderer rend;

    void Start()
    {
        rend = GetComponentInChildren<Renderer>();

        if (rend == null)
        {
            Debug.LogError("❌ No Renderer encontrado");
            return;
        }

        // SI NO EXISTE GameManager
        // no hacer nada
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("⚠ No hay GameManager");
            return;
        }

        switch (GameManager.Instance.currentLevel)
        {
            case 1:
                rend.material = level1Material;
                break;

            case 2:
                rend.material = level2Material;
                break;

            case 3:
                rend.material = level3Material;
                break;
        }

        if (GameManager.Instance.infiniteMode)
        {
            rend.material = level3Material;
        }
    }
}
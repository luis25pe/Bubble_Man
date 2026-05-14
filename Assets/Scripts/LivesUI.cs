using UnityEngine;

public class LivesUI : MonoBehaviour
{
    public GameObject[] heartSprites;

    public void UpdateHearts(int currentLives)
    {
        for (int i = 0; i < heartSprites.Length; i++)
        {
            if (heartSprites[i] != null)
                heartSprites[i].SetActive(i < currentLives);
        }
    }
}

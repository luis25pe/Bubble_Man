using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerType
    {
        Coin,
        Shield,
        Speed,
        Heart
    }

    public PowerType type;

    public float shieldDuration = 5f;

    void OnTriggerEnter(Collider other)
    {
        PlayerStats stats = other.GetComponent<PlayerStats>();

        if (stats == null)
            return;

        switch (type)
        {
            case PowerType.Coin:
                stats.AddCoin();
                break;

            case PowerType.Heart:
                stats.AddLife();
                break;

            case PowerType.Shield:
                stats.StartCoroutine(stats.Shield(shieldDuration));
                break;

            case PowerType.Speed:
                stats.StartCoroutine(stats.SpeedBoost());
                break;
        }

        Destroy(gameObject);
    }
}
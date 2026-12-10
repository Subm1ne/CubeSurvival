using UnityEngine;

// AZALTAN ŞEY: kırmızı küp (tuzak). Oyuncu değince canı azalır.
public class Trap : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    // Bir şey bu objenin içine girince çalışır
    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null) // değen şey oyuncu mu?
        {
            player.TakeDamage(damage);
        }
    }
}

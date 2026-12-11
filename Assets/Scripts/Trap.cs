using UnityEngine;

// AZALTAN ŞEY: kırmızı küp (tuzak). Oyuncu içine girince canı azalır.
public class Trap : MonoBehaviour
{
    [SerializeField] private int damage = 20;     // Ne kadar hasar vereceği (Inspector'dan değişir)

    // Bir şey bu küpün içine girince Unity bunu kendisi çağırır.
    // Çalışması için: bu küpte "Is Trigger" açık, oyuncuda Rigidbody var.
    void OnTriggerEnter(Collider other)           // other = içine giren şey
    {
        PlayerController player = other.GetComponent<PlayerController>();  // Giren şey oyuncu mu?

        if (player != null)                       // Evet, oyuncuysa (null = boş/yok)
        {
            player.TakeDamage(damage);            // Oyuncunun canını azalt
        }
    }
}

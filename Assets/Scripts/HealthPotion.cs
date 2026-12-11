using UnityEngine;

// ARTIRAN ŞEY: yeşil küp (iksir). Oyuncu içine girince canı artar, iksir kaybolur.
public class HealthPotion : MonoBehaviour
{
    [SerializeField] private int healAmount = 30;  // Ne kadar can vereceği (Inspector'dan değişir)

    void OnTriggerEnter(Collider other)            // Bir şey bu küpün içine girince Unity bunu çağırır
    {
        PlayerController player = other.GetComponent<PlayerController>();  // Giren şey oyuncu mu?

        if (player != null)                        // Evet, oyuncuysa
        {
            player.Heal(healAmount);               // Canını artır
            Destroy(gameObject);                   // İksiri sahneden sil (tek kullanımlık)
        }
    }
}

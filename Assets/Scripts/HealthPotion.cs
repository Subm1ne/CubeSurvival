using UnityEngine;

// ARTIRAN ŞEY: yeşil küp (iksir). Oyuncu değince canı artar, iksir kaybolur.
public class HealthPotion : MonoBehaviour
{
    [SerializeField] private int healAmount = 30;

    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.Heal(healAmount);
            Destroy(gameObject); // iksiri sahneden sil
        }
    }
}

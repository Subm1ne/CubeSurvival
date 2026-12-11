using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}

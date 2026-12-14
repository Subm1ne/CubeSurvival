using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] protected int amount = 20;
    [SerializeField] private bool destroyOnUse = false;

    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            Apply(player);

            if (destroyOnUse)
            {
                Destroy(gameObject);
            }
        }
    }

    protected virtual void Apply(PlayerController player)
    {
        Debug.Log(gameObject.name + " oyuncuya dokundu");
    }
}

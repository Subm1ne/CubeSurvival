using UnityEngine;

public abstract class Interactable : MonoBehaviour, IDescribable
{
    [SerializeField] protected int amount = 20;
    [SerializeField] private bool destroyOnUse = false;

    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            Debug.Log(gameObject.name + " oyuncuya dokundu");
            Apply(player);

            if (destroyOnUse)
            {
                Destroy(gameObject);
            }
        }
    }

    protected abstract void Apply(PlayerController player);

    public virtual string Describe()
    {
        return gameObject.name + ": ";
    }
}

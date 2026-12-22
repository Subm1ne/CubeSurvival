using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private List<Interactable> items;

    void Start()
    {
        ShowInfo(player);

        foreach (Interactable item in items)
        {
            Debug.Log(item.Describe());
        }
    }

    private void ShowInfo(IDescribable thing)
    {
        Debug.Log(thing.Describe());
    }
}

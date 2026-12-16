using UnityEngine;

public class TableInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject knife;

    void Start()
    {
        if (knife != null) knife.SetActive(false);
    }

    /// <summary>
    /// If player interacts with table, knife shows up and can be picked ip
    /// </summary>
    /// <param name="player"></param>
    public void Interact(PlayerMovement player)
    {
        Debug.Log("You found the knife");
        // Open the table and knife shows up
        if (knife != null) knife.SetActive(true);
    }
}

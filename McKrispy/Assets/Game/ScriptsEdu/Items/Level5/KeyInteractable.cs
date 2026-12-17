using UnityEngine;

public class KeyInteractable : MonoBehaviour, IInteractable
{
    public void Interact(PlayerMovement player)
    {
        player.PickUpKey();
        gameObject.SetActive(false);
    }
}

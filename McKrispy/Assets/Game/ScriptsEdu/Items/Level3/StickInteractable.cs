using UnityEngine;

public class StickInteractable : MonoBehaviour, IInteractable
{
    public void Interact(PlayerMovement player)
    {
        print("You obteined the STICK");
        player.PickUpStick();
        gameObject.SetActive(false);
    }
}

using UnityEngine;

public class SantaInteractable : MonoBehaviour, IInteractable
{
    public void Interact(PlayerMovement player)
    {
        if (!player.isHoldingGun)
        {
            Debug.Log("Nothing happens");
        }
        else if (player.isHoldingGun)
        {
            Debug.Log("You gave Santa the gun | Level Completed");
            GameManager.gmInstance.IsLevelSuccess();
        }
    }
}

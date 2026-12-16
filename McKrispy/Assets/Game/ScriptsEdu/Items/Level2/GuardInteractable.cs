using UnityEngine;

public class GuardInteractable : MonoBehaviour, IInteractable
{
    private bool isGuardHoldingGun = true;
    public void Interact(PlayerMovement player)
    {
        if (!isGuardHoldingGun)
        {
            Debug.Log("Nothing happens");
        }
        else if (isGuardHoldingGun == true)
        {
            isGuardHoldingGun = false;
            Debug.Log("You stole the guard's gun");
            player.PickUpGun();
        }
    }
}

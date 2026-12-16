using UnityEngine;

public class MannequinInteractable : MonoBehaviour, IInteractable
{
    public void Interact(PlayerMovement player)
    {
        if (!player.isHoldingGun)
        {
            Debug.Log("You got shot | Game Over");
            GameManager.gmInstance.IsLevelFailed();
        }
        else if (player.isHoldingGun)
        {
            Debug.Log("You got a bonner | Game Over");
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}

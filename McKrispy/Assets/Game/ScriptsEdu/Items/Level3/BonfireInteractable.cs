using UnityEngine;

public class BonfireInteractable : MonoBehaviour, IInteractable
{
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingStick)
        {
            Debug.LogWarning("BAD ENDING, you have been burned");
            GameManager.gmInstance.IsLevelFailed();
        }
        else
        {
            Debug.LogWarning("BAD ENDING, you have been burned");
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}

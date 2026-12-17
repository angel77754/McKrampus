using UnityEngine;

public class BonfireInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator playerAnimator;
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingStick)
        {
            Debug.LogWarning("BAD ENDING, you have been burned");
            playerAnimator.SetBool("isFire", true);
            GameManager.gmInstance.IsLevelFailed();
        }
        else
        {
            Debug.LogWarning("BAD ENDING, you have been burned");
            playerAnimator.SetBool("isFire", true);
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}

using UnityEngine;

public class SantaInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator animator;
    public void Interact(PlayerMovement player)
    {
        if (!player.isHoldingGun)
        {
            Debug.Log("Nothing happens");
        }
        else if (player.isHoldingGun)
        {
            Debug.Log("You gave Santa the gun | Level Completed");
            player.PickUpGun();
            animator.SetBool("hasGun", true);
            GameManager.gmInstance.IsLevelSuccess();
        }
    }
}

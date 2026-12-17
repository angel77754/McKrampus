using UnityEngine;

public class SantaInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator santaAnimator;
    [SerializeField] private Animator guardAnimator;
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
            santaAnimator.SetBool("hasGun", true);
            guardAnimator.SetBool("isShot", true);
            GameManager.gmInstance.IsLevelSuccess();
        }
    }
}

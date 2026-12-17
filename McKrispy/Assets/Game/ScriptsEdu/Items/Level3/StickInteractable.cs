using UnityEngine;

public class StickInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator animator;
    public void Interact(PlayerMovement player)
    {
        print("You obteined the STICK");
        player.PickUpStick();
        gameObject.SetActive(false);
        animator.SetBool("isHoldingStick", true);
    }
}

using UnityEngine;

public class GuardInteractable : MonoBehaviour, IInteractable
{
    private bool isGuardHoldingGun = true;

    [SerializeField] private Animator animator;

    private void Start()
    {
        isGuardHoldingGun = true;
        animator.SetBool("isHoldingGun", isGuardHoldingGun);
    }

    public void Interact(PlayerMovement player)
    {
        if (!isGuardHoldingGun)
        {
            Debug.Log("Nothing happens");
            //animator.SetBool("isHoldingGun", isGuardHoldingGun);
            //isGuardHoldingGun = true;
        }
        else if (isGuardHoldingGun == true)
        {
            isGuardHoldingGun = false;
            Debug.Log("You stole the guard's gun");
            player.PickUpGun();
        }
        animator.SetBool("isHoldingGun", isGuardHoldingGun);
    }
}

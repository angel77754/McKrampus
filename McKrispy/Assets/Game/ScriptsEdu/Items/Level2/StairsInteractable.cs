using UnityEngine;

public class StairsInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator stairsAnimator;
    private bool isGunOnStairs = false;

    void Start()
    {

    }
    public void Interact(PlayerMovement player)
    {
        if (!player.isHoldingGun && !isGunOnStairs)
        {
            Debug.Log("You got crushed | Game Over");
            GameManager.gmInstance.IsLevelFailed();
        }
        else if (player.isHoldingGun)
        {
            isGunOnStairs = true;
            Debug.Log("You lost the gun");
            player.PickUpGun();
        }
        else if (!player.isHoldingGun && isGunOnStairs == true)
        {
            Debug.Log("You retrieved the gun");
            player.PickUpGun();
        }
    }
}

using UnityEngine;

public class StairsInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator stairsAnimator;
    [SerializeField] private GameObject playerSprite;
    private bool isGunOnStairs = false;

    void Start()
    {
        stairsAnimator.SetBool("playerHasGun", true);
    }

    public void Interact(PlayerMovement player)
    {
        if (!player.isHoldingGun && !isGunOnStairs)
        {
            Debug.Log("You got crushed | Game Over");
            stairsAnimator.SetBool("playerHasGun", false);
            playerSprite.SetActive(false);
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

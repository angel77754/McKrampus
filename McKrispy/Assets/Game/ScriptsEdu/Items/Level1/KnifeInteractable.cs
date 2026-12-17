using UnityEngine;

public class KnifeInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator animator;

    /// <summary>
    /// If player clicks on knife, picks it up and calls the PickUpKnife method
    /// </summary>
    /// <param name="player"></param>
    public void Interact(PlayerMovement player)
    {
        Debug.Log("You picked up the knife");
        player.PickUpKnife();
        gameObject.SetActive(false);
        animator.SetBool("isHoldingKnife", true);
    }
}


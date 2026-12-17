using UnityEngine;

public class HunterInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject goodEnding;
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingStick)
        {
            Debug.Log("GOOD ENDING, a deer has falled from the tree");
            goodEnding.SetActive(true);
            GameManager.gmInstance.IsLevelSuccess();
        }
        else
        {
            Debug.Log("Nothing happen");
        }
    }
}

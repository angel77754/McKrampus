using UnityEngine;

public class TreeInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject BadEnding;
    [SerializeField] private GameObject playerSprite;
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingStick)
        {
            Debug.Log("Nothing Happen");
        }
        else
        {
            Debug.LogWarning("BAD ENDING, an eye has droped from the tree");
            BadEnding.SetActive(true);
            playerSprite.SetActive(false);
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}

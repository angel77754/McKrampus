using UnityEngine;

public class TreeInteractable : MonoBehaviour, IInteractable
{
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingStick)
        {
            Debug.Log("Nothing Happen");
        }
        else
        {
            Debug.LogWarning("BAD ENDING, an eye has droped from the tree");
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}

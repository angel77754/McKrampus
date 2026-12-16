using UnityEngine;

public class FridgeInteractable : MonoBehaviour, IInteractable
{

    /// <summary>
    /// If player clicks on it, checks if the knife is being held and interacts depending on that
    /// </summary>
    /// <param name="player"></param>
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingKnife)
        {
            Debug.Log("The child is happy! | Level Completed");
            GameManager.gmInstance.IsLevelSuccess();
        }
        else
        {
            Debug.Log("The child is traumatized | Game Over");
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}


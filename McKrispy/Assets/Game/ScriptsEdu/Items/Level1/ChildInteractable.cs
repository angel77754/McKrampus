using UnityEngine;

public class ChildInteractable : MonoBehaviour, IInteractable
{

    /// <summary>
    /// If player clicks on it, checks if the knife is being held and interacts depending on that
    /// </summary>
    /// <param name="player"></param>
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingKnife)
        {
            Debug.Log("You killed the child | Game Over");
            GameManager.gmInstance.IsLevelFailed();
        }
        else
        {
            Debug.Log("Child killed you | Game Over");
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}

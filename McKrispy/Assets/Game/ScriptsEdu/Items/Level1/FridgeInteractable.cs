using UnityEngine;

public class FridgeInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject badEnding;
    [SerializeField] private GameObject goodEnding;
    void Awake()
    {
        badEnding.SetActive(false);
        goodEnding.SetActive(false);
    }
    /// <summary>
    /// If player clicks on it, checks if the knife is being held and interacts depending on that
    /// </summary>
    /// <param name="player"></param>
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingKnife)
        {
            Debug.Log("The child is happy! | Level Completed");
            goodEnding.SetActive(true);
            GameManager.gmInstance.IsLevelSuccess();
        }
        else
        {
            Debug.Log("The child is traumatized | Game Over");
            badEnding.SetActive(true);
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}


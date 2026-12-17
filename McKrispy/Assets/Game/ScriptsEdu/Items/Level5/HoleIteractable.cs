using UnityEngine;

public class HoleIteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject badEnding;
    [SerializeField] private GameObject goodEnding;
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingKey)
        {
            goodEnding.SetActive(true);
            GameManager.gmInstance.IsLevelSuccess();
        }
        else
        {
            badEnding.SetActive(true);
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}

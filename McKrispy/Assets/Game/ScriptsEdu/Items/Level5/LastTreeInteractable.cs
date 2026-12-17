using UnityEngine;

public class LastTreeInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject badEnding;
    public void Interact(PlayerMovement player)
    {
        badEnding.SetActive(true);
        GameManager.gmInstance.IsLevelSuccess();
    }
}

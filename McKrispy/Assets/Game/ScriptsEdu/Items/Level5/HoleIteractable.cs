using UnityEngine;

public class HoleIteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject badEnding;
    public void Interact(PlayerMovement player)
    {
        badEnding.SetActive(true);
    }
}

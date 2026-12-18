using UnityEngine;

public class MannequinInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject badEndingGun;
    [SerializeField] private GameObject badEnding;
    public void Interact(PlayerMovement player)
    {
        if (!player.isHoldingGun)
        {
            Debug.Log("You got shot | Game Over");
            badEnding.SetActive(true);
            GameManager.gmInstance.IsLevelFailed();
        }
        else if (player.isHoldingGun)
        {
            Debug.Log("You got a bonner | Game Over");
            badEndingGun.SetActive(true);
            GameManager.gmInstance.IsLevelFailed();
        }
    }
}

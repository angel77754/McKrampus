using UnityEngine;

public class HunterInteractable : MonoBehaviour, IInteractable
{
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingStick)
        {
            Debug.Log("GOOD ENDING, a deer has falled from the tree");
            GameManager.gmInstance.IsLevelSuccess();
        }
        else
        {
            Debug.Log("Nothing happen");
        }
    }
}

using UnityEngine;

public class RussiansInteractable : MonoBehaviour, IInteractable
{
    public void Interact(PlayerMovement player)
    {
        if (player.isHoldingStick)
        {
            Debug.Log("Nothing Happen");
        }
        else
        {
            Debug.Log("Nothing happen");
        }
    }
}

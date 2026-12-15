using UnityEngine;

public class OvenInteractable : MonoBehaviour, IInteractable
{
    private bool isOn = false;

    /// <summary>
    /// When clicked on it, toggles between on and off
    /// </summary>
    /// <param name="player"></param>
    public void Interact(PlayerMovement player)
    {
        isOn = !isOn;
        Debug.Log(isOn ? "You turned on the oven" : "You turned off the oven");
    }
}


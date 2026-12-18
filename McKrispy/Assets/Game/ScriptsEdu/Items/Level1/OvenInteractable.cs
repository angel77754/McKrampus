using UnityEngine;

public class OvenInteractable : MonoBehaviour, IInteractable
{
    private bool isOn = false;
    [SerializeField] private Animator animator;

    /// <summary>
    /// When clicked on it, toggles between on and off
    /// </summary>
    /// <param name="player"></param>
    public void Interact(PlayerMovement player)
    {
        isOn = !isOn;
        if (isOn)
        {
            animator.SetBool("Failed", true);
            //GameManager.gmInstance.IsLevelFailed();
        }
        else
        {
            animator.SetBool("Failed", false);

        }
    }
}


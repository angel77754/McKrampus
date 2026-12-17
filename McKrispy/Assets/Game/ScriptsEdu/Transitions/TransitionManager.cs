using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    [SerializeField] private Animator transitionAnimator;
    [SerializeField] private GameObject animationSprite;

    public void StartAnimation()
    {
        animationSprite.SetActive(true);
    }

    public void ChangeScene()
    {
        GameManager.gmInstance.Transitioning();
    }
}

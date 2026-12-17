using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    [SerializeField] private Animator transitionAnimator;
    [SerializeField] private GameObject animationSprite;
    [SerializeField] private GameObject mccSprite;

    public void StartAnimation()
    {
        animationSprite.SetActive(true);
    }

    public void ChangeScene()
    {
        GameManager.gmInstance.Transitioning();
    }

    public void StartLogoAnimation()
    {
        mccSprite.SetActive(true);
    }
}

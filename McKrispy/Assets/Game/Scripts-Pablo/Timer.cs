using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] private TransitionManager tM;
    private float time;

    public float maxTimer = 20;

    public TextMeshProUGUI textTimer;

    void Awake()
    {
        time = maxTimer;
    }
    public void Update()
    {
        Clock();
    }
    public void Clock()
    {
        if (time >= 0)
        {
            time -= Time.deltaTime;
            textTimer.text = "" + Mathf.Ceil(time).ToString();
        }
        else
        {
            GameManager.gmInstance.Transitioning();
            tM.StartAnimation();
        }
    }
}

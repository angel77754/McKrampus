using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    private float time;

    public float maxTimer = 20;

    public TextMeshProUGUI textTimer;
    private MenuTransition mT;
    void Awake()
    {
        mT = GetComponent<MenuTransition>();
        time = maxTimer;
    }
    public void Update()
    {
        if (time >= 0)
        {
            time -= Time.deltaTime;
            textTimer.text = "" + Mathf.Ceil(time).ToString();
        }
        else
        {
            mT.CheckCompleted();
        }
    }
}

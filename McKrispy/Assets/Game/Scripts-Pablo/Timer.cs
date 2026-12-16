using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    private float time;

    public float maxTimer = 20;

    public TextMeshProUGUI textTimer;
    private GameManager gM;
    void Awake()
    {

        time = maxTimer;
    }
    public void Update()
    {
        FindThings();
        Clock();
    }

    public void FindThings()
    {
        if (gM == null)
        {
            gM = FindAnyObjectByType<GameManager>();
        }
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
            gM.CheckCompleted(gM.levelDefeat);
        }
    }
}

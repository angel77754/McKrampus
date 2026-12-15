using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    private float tiempo;

    public float maxTimer = 20;

    public TextMeshProUGUI textoTimer;
    private MenuTransition mT;
    void Awake()
    {
        mT = GetComponent<MenuTransition>();
        tiempo = maxTimer;
    }
    public void Update()
    {
        if (tiempo >= 0)
        {
            tiempo -= Time.deltaTime;
            textoTimer.text = "" + Mathf.Ceil(tiempo).ToString();
        }
        else
        {
            mT.CheckCompleted();
        }
    }
}

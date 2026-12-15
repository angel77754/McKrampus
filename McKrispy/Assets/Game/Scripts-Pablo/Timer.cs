using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Timer : MonoBehaviour
{
    public float tiempo = 10;
public TextMeshProUGUI textoTimer;

    public void Update()
    {

        tiempo -= Time.deltaTime;
        textoTimer.text = "" + Mathf.Floor(tiempo).ToString();
        if(tiempo <= 0)
        {
            Debug.Log("perdiste-L-Bozo");
            Time.timeScale = 0f;
        }
    }
}

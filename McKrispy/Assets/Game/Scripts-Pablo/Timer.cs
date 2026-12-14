using UnityEngine;

public class Timer : MonoBehaviour
{
    public float tiempo = 10;

    public void Update()
    {
        tiempo -= Time.deltaTime;
        if(tiempo <= 0)
        {
            Debug.Log("perdiste-L-Bozo");
            Time.timeScale = 0f;
        }
    }
}

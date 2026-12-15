using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager gmInstance;

    void Awake()
    {
        if (gmInstance == null)
        {
            gmInstance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

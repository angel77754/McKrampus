using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager gmInstance;
    public int level1Succes = 1;
    public int levelDefeat;
    private int level;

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
    public void SceneChange(string scene)
    {
        SceneManager.LoadScene(scene);
    }
    IEnumerator ChangeLevel(int levelCompleted)
    {
        level = SceneManager.GetActiveScene().buildIndex; //esto recoge el indice de la escena actual IMPORTANTE: todas las escenas tienen que ir en sus respectivos indices
        yield return new WaitForSeconds(3);
        ++level;
        //esta condicion dice cuando empieza el bucle
        if (level == 5) //el numero igualado es el ultimo indice de las escenas +1
        {
            switch (levelCompleted)
            {
                case 0:
                    level = 1;
                    break;
                case 1:
                    level = 2;
                    break;
            }

        }
        SceneChange("Level " + level);
    }
    public void CheckCompleted(int levelCompleted)
    {
        StartCoroutine(ChangeLevel(levelCompleted));
    }
}

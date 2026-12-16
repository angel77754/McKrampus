using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager gmInstance;
    private bool _isCompleted = false;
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
    IEnumerator ChangeLevel()
    {
        level = SceneManager.GetActiveScene().buildIndex; //esto recoge el indice de la escena actual IMPORTANTE: todas las escenas tienen que ir en sus respectivos indices
        yield return new WaitForSeconds(3);
        ++level;
        //esta condicion dice cuando empieza el bucle
        if (level == 5) //el numero igualado es el ultimo indice de las escenas +1
        {
            level = 1;
        }
        SceneChange("Level " + level);
    }
    public void CheckCompleted()
    {
        if (!_isCompleted)
        {
            StartCoroutine("ChangeLevel");
        }
    }
}

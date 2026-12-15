using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuTransition : MonoBehaviour
{
    private bool _isCompleted = false;
    private int level;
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
        if (level == 3) //el numero igualado es el ultimo indice de las escenas +1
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

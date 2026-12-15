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
        level = SceneManager.GetActiveScene().buildIndex;
        yield return new WaitForSeconds(3);
        ++level;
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

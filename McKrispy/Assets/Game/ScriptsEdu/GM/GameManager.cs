using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;

[System.Serializable]
public class LevelData
{
    public string sceneName;
    public bool isCompleted;
}

public class GameManager : MonoBehaviour
{
    public static GameManager gmInstance;
    [SerializeField] private List<LevelData> levels = new List<LevelData>();

    public bool _isTransitioning { get; private set; } = false;
    public bool levelSuccess { get; private set; }
    public bool levelFailed { get; private set; }
    private int currentLevelIndex = 0;

    void Awake()
    {
        if (gmInstance == null)
        {
            gmInstance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void IsLevelSuccess()
    {
        levelSuccess = true;
        levelFailed = false;

        if (currentLevelIndex < levels.Count)
        {
            levels[currentLevelIndex].isCompleted = true;
        }
        Transitioning();
    }

    public void IsLevelFailed()
    {
        levelSuccess = false;
        levelFailed = true;

        if (currentLevelIndex < levels.Count)
        {
            levels[currentLevelIndex].isCompleted = false;
        }
        Transitioning();
    }
    public void SceneChange(string scene)
    {
        levelFailed = false;
        levelSuccess = false;
        _isTransitioning = false;

        SceneManager.LoadScene(scene);
    }
    IEnumerator ChangeLevel()
    {
        currentLevelIndex++;
        if (SceneManager.GetActiveScene().name == "PressStart")
        {
            yield return new WaitForSeconds(2f);
            currentLevelIndex = 0;
            SceneChange(levels[currentLevelIndex].sceneName);
        }
        else
        {
            yield return new WaitForSeconds(10f);
            if (currentLevelIndex >= levels.Count)
            {
                currentLevelIndex = 0;

                List<LevelData> remainingLevels = new List<LevelData>();

                foreach (LevelData level in levels)
                {
                    if (!level.isCompleted)
                    {
                        remainingLevels.Add(level);
                    }
                }

                if (remainingLevels.Count == 0)
                {
                    Debug.Log("All levels completed!");
                    SceneChange("Victory");
                    yield break;
                }

                levels = remainingLevels;
            }
            Debug.Log(currentLevelIndex);
            SceneChange(levels[currentLevelIndex].sceneName);
        }

    }
    public void Transitioning()
    {
        if (!_isTransitioning)
        {
            _isTransitioning = true;
            StartCoroutine(ChangeLevel());
        }
    }
}

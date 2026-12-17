using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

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
    private bool _isTransitioning = false;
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
        CheckCompleted();
    }

    public void IsLevelFailed()
    {
        levelSuccess = false;
        levelFailed = true;

        if (currentLevelIndex < levels.Count)
        {
            levels[currentLevelIndex].isCompleted = false;
        }
        CheckCompleted();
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
        yield return new WaitForSeconds(10f);
        currentLevelIndex++;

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
                yield break;
            }

            levels = remainingLevels;
        }

        SceneChange(levels[currentLevelIndex].sceneName);
    }
    public void CheckCompleted()
    {
        if (!_isTransitioning)
        {
            _isTransitioning = true;
            StartCoroutine(ChangeLevel());
        }
    }
}

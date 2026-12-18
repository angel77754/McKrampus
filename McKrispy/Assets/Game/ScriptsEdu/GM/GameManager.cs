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

    /*
        [Header("Pre-Level 1 Intro Animation")]
        [SerializeField] private Image introDisplay;
        [SerializeField] private Sprite[] introFrames;
        [SerializeField] private float frameDuration = 0.5f;
    */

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
    /*
        public void StartGameWithIntro()
        {
            if (levels.Count == 0)
            {
                Debug.LogError("Blocked: Levels list is empty on GameManager!");
                return;
            }

            StopAllCoroutines();
            _isTransitioning = false;

            Time.timeScale = 1f;
            currentLevelIndex = 0;

            if (introDisplay != null && introFrames.Length > 0)
            {
                StartCoroutine(PlayPreLevelIntro());
            }
            else
            {
                Debug.LogWarning("Intro Display or Frames missing-loading level 1 directly");
                SceneChange(levels[0].sceneName);
            }
        }
            IEnumerator PlayPreLevelIntro()
            {
                _isTransitioning = true;
                introDisplay.gameObject.SetActive(true);

                for (int i = 0; i < introFrames.Length; i++)
                {
                    introDisplay.sprite = introFrames[i];
                    yield return new WaitForSeconds(frameDuration);
                }

                introDisplay.gameObject.SetActive(false);
                SceneChange(levels[0].sceneName);
            }
            */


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

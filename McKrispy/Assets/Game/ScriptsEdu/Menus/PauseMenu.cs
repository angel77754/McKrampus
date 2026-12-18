using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuContainer;
    private bool isGamePaused;
    void Start()
    {
        pauseMenuContainer.SetActive(false);
        isGamePaused = false;
    }
    void Update()
    {
        PauseMenuToggle();
    }

    /// <summary>
    /// Método que controla con un solo input la pausa del juego
    /// </summary>
    public void PauseMenuToggle()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isGamePaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    /// <summary>
    /// Método para que aparezca el menú de pausa
    /// </summary>
    private void PauseGame()
    {
        pauseMenuContainer.SetActive(true);
        Time.timeScale = 0;
        isGamePaused = true;
    }

    /// <summary>
    /// Método para reanudar el juego y que desaparezca el menú de pausa
    /// </summary>
    public void ResumeGame()
    {
        pauseMenuContainer.SetActive(false);
        Time.timeScale = 1;
        isGamePaused = false;
    }

    /// <summary>
    /// Método que controla el funcionamiento del botón Exit del menú de pausa
    /// </summary>
    public void MainMenuButton()
    {
        isGamePaused = false;
        Time.timeScale = 1;
        GameManager.gmInstance.SceneChange("PressStart");
    }
}

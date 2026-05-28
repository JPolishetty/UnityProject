using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public void PauseGame()
    {
        if (!SceneManager.GetSceneByName("PauseScene").isLoaded)
        {
            Time.timeScale = 0f;
            SceneManager.LoadScene("PauseScene", LoadSceneMode.Additive);
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;

        if (SceneManager.GetSceneByName("PauseScene").isLoaded)
            SceneManager.UnloadSceneAsync("PauseScene");
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        if (SceneManager.GetSceneByName("PauseScene").isLoaded)
            SceneManager.UnloadSceneAsync("PauseScene");

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("QUIT GAME");
    }
}

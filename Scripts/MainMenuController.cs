using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
         Debug.Log("entered");
        // If an old GameManager exists from previous play, remove it completely
        if (GameManager.Instance != null)
            Destroy(GameManager.Instance.gameObject);

        // Load the main game scene
        SceneManager.LoadScene("MainGame");
         Debug.Log("exited");
    }

    public void ShowInstructions()
    {
        SceneManager.LoadScene("InstructionsScene");
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game has exited");
    }
}

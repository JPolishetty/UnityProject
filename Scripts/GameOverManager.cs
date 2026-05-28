using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // only if using TextMeshPro

public class GameOverManager : MonoBehaviour
{
    public TMP_Text finalScoreText; // or Text for UI Text
    private int score;

    void Start()
    {
        // Get score from GameManager (assuming singleton)
        if (GameManager.Instance != null)
        {
            score = GameManager.Instance.score;
            finalScoreText.text = "Score: " + score;
        }
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f; 
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayAgain(); // resets state and loads MainGame
        }
        else
        {
            SceneManager.LoadScene("MainGame"); // fallback
        }
    }



    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseButtonHandler : MonoBehaviour
{
    public void OnPauseButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
        }
    }
}

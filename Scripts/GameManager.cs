using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public Image[] hearts;
    public TMP_Text scoreText;

    [Header("UI Sprites")]
    public Sprite aliveHeartSprite;
    public Sprite deadHeartSprite;

    [Header("Game Settings")]
    public int score = 0;
    public int misses = 0;
    public int maxMisses = 3;
    [Header("UI Sounds")]
    public AudioClip pauseSound;
    public AudioClip resumeSound;
    public AudioClip missedFruitSound; 

    [Header("Prefabs")]
    public GameObject pausePanelPrefab; // assign in inspector
    private GameObject pausePanelInstance;
    private AudioSource audioSource;
    private bool isGameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;

            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {

        if (this == null) return; // GameManager was destroyed
        if (Instance == null) return;
        if (scene.name == "MainGame")
        {
            // -------------------
            // Hearts and Score
            // -------------------
            GameObject heartsParent = GameObject.Find("Hearts");
            hearts = heartsParent != null ? heartsParent.GetComponentsInChildren<Image>() : null;

            GameObject scoreObj = GameObject.Find("ScoreText");
            scoreText = scoreObj != null ? scoreObj.GetComponent<TMP_Text>() : null;

            // -------------------
            // PausePanel setup
            // -------------------
            if (pausePanelInstance == null)
            {
                Canvas canvas = FindObjectOfType<Canvas>();
                if (canvas != null && pausePanelPrefab != null)
                {
                    pausePanelInstance = Instantiate(pausePanelPrefab, canvas.transform);
                    pausePanelInstance.SetActive(false);
                    AssignPausePanelButtons(pausePanelInstance);
                    Debug.Log("PausePanel instantiated and buttons assigned");
                }
                else
                {
                    Debug.LogError("Canvas or PausePanelPrefab missing!");
                }
            }

            // -------------------
            // Assign scene buttons
            // -------------------
            AssignSceneButtons();

            // -------------------
            // Reset game
            // -------------------
            ResetGameState();

            // -------------------
            // Debug check
            // -------------------
            StartCoroutine(CheckUIAndEventSystemNextFrame());
        }
    }

    private void AssignSceneButtons()
    {
        
        Button pauseBtn = GameObject.Find("PauseButton")?.GetComponent<Button>();
        if (pauseBtn != null)
        {
            pauseBtn.onClick.RemoveAllListeners();
            pauseBtn.onClick.AddListener(PauseGame);
            Debug.Log("PauseButton assigned");
        }
        else
        {
            Debug.LogError("PauseButton not found in scene!");
        }
        Debug.Log("PauseButton found: " + (pauseBtn != null));
    }

    private void AssignPausePanelButtons(GameObject panel)
    {
        if (panel == null) return;

        Button resumeBtn = panel.transform.Find("Resume")?.GetComponent<Button>();
        if (resumeBtn != null)
            resumeBtn.onClick.AddListener(ResumeGame);

        Button mainMenuBtn = panel.transform.Find("MenuButton")?.GetComponent<Button>();
        if (mainMenuBtn != null)
            mainMenuBtn.onClick.AddListener(GoToMainMenu);

        Button quitBtn = panel.transform.Find("Quit")?.GetComponent<Button>();
        if (quitBtn != null)
            quitBtn.onClick.AddListener(QuitGame);
    }

    private IEnumerator CheckUIAndEventSystemNextFrame()
    {
        yield return null;

        if (pausePanelInstance == null)
            Debug.LogError("PausePanel instance is still null!");
        else
            Debug.Log("PausePanel instance active: " + pausePanelInstance.activeSelf);

        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            Debug.LogError("No EventSystem found!");
        else
            Debug.Log("EventSystem present");
    }

    // ------------------- UI Updates -------------------
    private void UpdateHeartUI()
    {
        if (hearts == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
                hearts[i].sprite = (i < misses) ? deadHeartSprite : aliveHeartSprite;
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    // ------------------- Game Logic -------------------
    public void AddScore(int points)
    {
        if (isGameOver) return;

        score += points;
        UpdateScoreUI();
    }

    public void MissFruit()
    {
        if (isGameOver) return;

        misses++;
        UpdateHeartUI();

        if (audioSource != null && missedFruitSound != null)
            audioSource.PlayOneShot(missedFruitSound);

        if (misses >= maxMisses)
        {
            if (MusicManager.instance != null)
                MusicManager.instance.PlaySound("GameOver");

            StartCoroutine(GameOverSequence());
        }
    }

    // ------------------- Pause -------------------
    public void PauseGame()
    {
        Debug.Log("PauseGame called");

        if (pausePanelInstance == null)
        {
            Debug.LogError("PausePanel instance is null!");
            return;
        }

        pausePanelInstance.SetActive(true);
        Debug.Log("PausePanel activated: " + pausePanelInstance.activeSelf);
        Time.timeScale = 0f;

        if (audioSource != null && pauseSound != null)
            audioSource.PlayOneShot(pauseSound);
    }

    public void ResumeGame()
    {
        if (pausePanelInstance != null)
            pausePanelInstance.SetActive(false);

        Time.timeScale = 1f;
        Debug.Log("Game resumed");

        if (audioSource != null && pauseSound != null)
            audioSource.PlayOneShot(resumeSound);
    }

    // ------------------- Game Over -------------------
    private IEnumerator GameOverSequence()
    {
        isGameOver = true;
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene("GameOver");
    }

    // ------------------- Play Again -------------------
    public void PlayAgain()
    {
        SceneManager.LoadScene("MainGame");
    }

    // ------------------- Main Menu -------------------
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        //Destroy(gameObject);
        ResetGameState();
        SceneManager.LoadScene("MainMenu");
    }

    // ------------------- Quit -------------------
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ------------------- Reset -------------------
    private void ResetGameState()
    {
        score = 0;
        misses = 0;
        isGameOver = false;

        UpdateScoreUI();
        UpdateHeartUI();

        if (pausePanelInstance != null)
            pausePanelInstance.SetActive(false);

        Time.timeScale = 1f;
    }
}

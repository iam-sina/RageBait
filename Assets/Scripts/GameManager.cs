
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Text References")]
    public GameObject victoryText;
    public GameObject gameOverText;

    [Header("Pause Menu")]
    public GameObject pausePanel;
    public string mainMenuSceneName = "MainMenu";

    private bool isLevelComplete = false;
    private bool isPlayerDead = false;
    private bool isPaused = false;

    [Header("How To Play")]
    public GameObject howToPlayPanel;
    
    private static bool hasShownHowToPlay = false;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip gameOverSound;
    public AudioClip doorSound;



    void Start()
    {
        if (!hasShownHowToPlay && howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(true);
            Time.timeScale = 0f;
            hasShownHowToPlay = true;
        }
        else if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(false);
        }
    }

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isLevelComplete && !isPlayerDead)
        {
            if (isPaused) ResumeGame();
            else PauseGame();
            return;
        }

        if (isPaused) return;

        if (isLevelComplete && Input.anyKeyDown)
        {
            LoadNextLevel();
        }
        else if (isPlayerDead && Input.anyKeyDown)
        {
            RestartCurrentLevel();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void LoadMainMenu()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
        //Debug.Log("quit button click");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif

    }

    public void CompleteLevel()
    {
        if (isPlayerDead) return;

        isLevelComplete = true;

        if (audioSource != null && doorSound != null)
        {
            audioSource.PlayOneShot(doorSound);
        }

        if (victoryText != null)
        {
            victoryText.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void PlayerDied()
    {
        if (isLevelComplete) return;

        isPlayerDead = true;
        if (gameOverText != null) gameOverText.SetActive(true);
        Time.timeScale = 0f;
    }

    private void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    private void RestartCurrentLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void CloseHowToPlay()
{
        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(false);
        }
        Time.timeScale = 1f;
    }
}


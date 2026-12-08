using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Сердечки")]
    public UnityEngine.UI.Image[] hearts;

    public GameObject playerPrefab;
    public MazeGenerator mazeGenerator;

    [Header("HUD Элементы")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI pearlScoreText;
    public TextMeshProUGUI bubbleScoreText;

    [Header("Экраны")]
    public GameObject instructionsPanel;
    public GameObject skinPanel;
    public GameObject pausePanel;
    public GameObject mainMenuPanel;
    public GameObject topBarPanel;
    public GameObject winPanel;

    [Header("Экраны Поражения")]
    public GameObject timePanel;
    public GameObject lifePanel;

    [Header("Игровые настройки")]
    public float timeRemaining = 90f;

    private int pearlsCollected = 0;
    private int bubblesCollected = 0;
    private bool isGameActive = false;
    private bool isPaused = false;

    void Start()
    {
        if (PlayerPrefs.GetInt("AutoStart", 0) == 1)
        {
            PlayerPrefs.SetInt("AutoStart", 0);
            StartGame();
        }
        else
        {
            Time.timeScale = 0f;
            isGameActive = false;
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (topBarPanel != null) topBarPanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(false);
            if (timePanel != null) timePanel.SetActive(false);
            if (lifePanel != null) lifePanel.SetActive(false);
        }
    }

    public void StartGame()
    {
        // Звук кнопки
        if (AudioManager.instance != null) AudioManager.instance.PlayButtonSound();

        UpdateHearts(3);
        GameObject oldPlayer = GameObject.FindWithTag("Player");
        if (oldPlayer != null) Destroy(oldPlayer);

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (topBarPanel != null) topBarPanel.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (timePanel != null) timePanel.SetActive(false);
        if (lifePanel != null) lifePanel.SetActive(false);

        Time.timeScale = 1f;
        isGameActive = true;
        isPaused = false;

        timeRemaining = 90f; // Таймер на 1.5 минуты
        pearlsCollected = 0;
        bubblesCollected = 0;
        UpdateScoreText();

        mazeGenerator.GenerateMaze();
        Invoke("SpawnPlayer", 0.1f);
    }

    void Update()
    {
        if (!isGameActive || isPaused) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            GameOver_Time();
        }

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void AddScore(string type, int amount)
    {
        if (type == "Pearl") pearlsCollected += amount;
        else if (type == "Bubble") bubblesCollected += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (pearlScoreText != null) pearlScoreText.text = pearlsCollected.ToString();
        if (bubbleScoreText != null) bubbleScoreText.text = bubblesCollected.ToString();
    }

    public void UpdateHearts(int currentHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
            {
                if (i < currentHealth)
                    hearts[i].color = Color.white; // Яркое
                else
                    hearts[i].color = new Color(1f, 1f, 1f, 0.2f); // Прозрачное (20%)
            }
        }
    }

    public void TogglePause()
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayButtonSound();

        isPaused = !isPaused;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void GoToMainMenu()
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayButtonSound();

        Time.timeScale = 1f;
        PlayerPrefs.SetInt("AutoStart", 0);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void WinGame()
    {
        if (!isGameActive) return;
        isGameActive = false;
        Time.timeScale = 0f;

        if (AudioManager.instance != null) AudioManager.instance.sfxSource.PlayOneShot(AudioManager.instance.levelWin, 3f);

        if (winPanel != null) winPanel.SetActive(true);
        if (topBarPanel != null) topBarPanel.SetActive(false);
    }

    public void GameOver_Time()
    {
        if (!isGameActive) return;
        isGameActive = false;
        Time.timeScale = 0f;

        if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.timeOut);

        if (timePanel != null) timePanel.SetActive(true);
        if (topBarPanel != null) topBarPanel.SetActive(false);
    }

    public void GameOver_Life()
    {
        if (!isGameActive) return;
        isGameActive = false;
        Time.timeScale = 0f;

        if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.fishDied);

        if (lifePanel != null) lifePanel.SetActive(true);
        if (topBarPanel != null) topBarPanel.SetActive(false);
    }

    public void RestartGame()
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayButtonSound();

        PlayerPrefs.SetInt("AutoStart", 1);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void SpawnPlayer()
    {
        if (playerPrefab != null)
        {
            GameObject newPlayer = Instantiate(playerPrefab, mazeGenerator.playerSpawnPoint, Quaternion.identity);

            string skin = PlayerPrefs.GetString("Skin", "Default");
            SpriteRenderer sr = newPlayer.GetComponent<SpriteRenderer>();

            if (sr != null)
            {
                if (skin == "Red") sr.color = Color.red;
                else if (skin == "Yellow") sr.color = Color.yellow;
                else if (skin == "Green") sr.color = Color.green;
                else if (skin == "Blue") sr.color = new Color(0f, 0.5f, 1f);
                else if (skin == "Pink") sr.color = new Color(1f, 0.4f, 0.7f);
                else sr.color = Color.white;
            }

            CameraFollow cam = FindAnyObjectByType<CameraFollow>();
            if (cam != null) cam.target = newPlayer.transform;
        }
    }



    public void OpenInstructions()
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayButtonSound();

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (topBarPanel != null) topBarPanel.SetActive(false);
        if (instructionsPanel != null) instructionsPanel.SetActive(true);
    }

    public void OpenSkins()
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayButtonSound();

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (topBarPanel != null) topBarPanel.SetActive(false);
        if (skinPanel != null) skinPanel.SetActive(true);
    }

    public void CloseSubMenu()
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayButtonSound();

        if (instructionsPanel != null) instructionsPanel.SetActive(false);
        if (skinPanel != null) skinPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void SetSkinColor(string colorName)
    {
        if (AudioManager.instance != null) AudioManager.instance.PlayButtonSound();

        PlayerPrefs.SetString("Skin", colorName);
        Debug.Log("Скин выбран: " + colorName);
    }
}
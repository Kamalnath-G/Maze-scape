using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum Difficulty
{
    EASY,
    MEDIUM,
    HARD
}

public class GameManager : MonoBehaviour
{
    public Slider musicVolumeSlider;
    public Slider soundVolumeSlider;
    public TextMeshProUGUI difficultyText;

    public GameObject clock;
    public GameObject gameOverWindow;
    public GameObject victoryWindow;
    public GameObject menuWindow;
    public GameObject mainMenuWindow;
    public GameObject soundWindow;


    public AudioManager audioManager;

    public CursorLockMode cursor;

    Vector2Int mazeSize;

    public Difficulty gameDifficulty;

    public static GameManager Instance { get; set; }

    public bool isGameOver;
    public bool isMenuActive = true;
    public bool isMapActive = false;
    public bool isEscPressed;
    public bool isMazeGenerated = false;

    private void Awake()
    {
        Instance = this;

        musicVolumeSlider.onValueChanged.AddListener(UpdateMusicVolume);
        soundVolumeSlider.onValueChanged.AddListener(UpdateSoundVolume);
    }

    // Start is called before the first frame update
    void Start()
    {

        gameOverWindow = GameObject.Find("GameOverWindow");
        victoryWindow = GameObject.Find("VictoryWindow");
        menuWindow = GameObject.Find("MenuWindow");
        soundWindow = GameObject.Find("SoundWindow");
        mainMenuWindow = GameObject.Find("MainMenuWindow");
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        if (gameOverWindow == null)
        {
            return;
        }
        if (victoryWindow == null)
        {
            return;
        }
        if (menuWindow == null)
        {
            return;
        }
        if (mainMenuWindow == null)
        {
            return;
        }
        if (soundWindow == null)
        {
            return;
        }
        if (audioManager.bgMusicSource == null)
        {
            return;
        }

        isGameOver = true;

        isEscPressed = false;


        // Set slider value to current volume
        musicVolumeSlider.value = audioManager.bgMusicSource.volume;
        if (audioManager.audioSources.Count > 0)
        {
            soundVolumeSlider.value = audioManager.audioSources[audioManager.audioSources.Count - 1].volume;
        }

    }

    // Update is called once per frame
    void Update()
    {
        if(!isMenuActive)
        {
            gameOverWindow.SetActive(false);
            victoryWindow.SetActive(false);
            menuWindow.SetActive(false);
            soundWindow.SetActive(false);
            mainMenuWindow.SetActive(false);
            clock.SetActive(true);
        }

        if (isMenuActive || isMapActive)
        {
            cursor = CursorLockMode.None;
        }
        else
        {
            cursor = CursorLockMode.Locked;
        }

        PauseMenu();
        HandleMusic();

 
    }

    public void AdjustDifficulty()
    {
        // Increase the difficulty level
        switch (gameDifficulty)
        {
            case Difficulty.EASY:
                gameDifficulty = Difficulty.MEDIUM;
                difficultyText.text = "" + Difficulty.MEDIUM;
                break;
            case Difficulty.MEDIUM:
                gameDifficulty = Difficulty.HARD;
                difficultyText.text = "" + Difficulty.HARD;
                break;
            case Difficulty.HARD:
                gameDifficulty = Difficulty.EASY;
                difficultyText.text = "" + Difficulty.EASY;
                break;
        }
        isMazeGenerated = false;
    }

    public Vector2Int SetGameDifficulty()
    {
        switch (gameDifficulty)
        {
            case Difficulty.EASY:
                mazeSize = new Vector2Int(10, 10);
                break;
            case Difficulty.MEDIUM:
                mazeSize = new Vector2Int(20, 20);
                break;
            case Difficulty.HARD:
                mazeSize = new Vector2Int(30, 30);
                break;
        }

        return mazeSize;
    }

    void PauseMenu()
    {
        if (Input.GetKeyUp(KeyCode.Escape) && isEscPressed == false && isMenuActive == false)
        {
            //cursor = CursorLockMode.None;
            Time.timeScale = 0f;
            menuWindow.SetActive(true);
            isEscPressed = true;
            isMenuActive = true;
        }
        else if (Input.GetKeyUp(KeyCode.Escape) && isEscPressed == true && isMenuActive == false)
        {
            Time.timeScale = 1f;
            menuWindow.SetActive(false);
            isEscPressed = false;
            //cursor = CursorLockMode.Locked;
            isMenuActive = false;
        }
    }

    void HandleMusic()
    {
        if (isMenuActive)
        {
            if (audioManager.bgMusicSource != null && audioManager.bgMusicSource.enabled)
            {
                audioManager.bgMusicSource.enabled = !enabled;
                audioManager.menuMusicSource.enabled = enabled;
                audioManager.MenuMusic();
            }
        }
        else
        {
            if (audioManager.bgMusicSource != null && audioManager.menuMusicSource.enabled)
            {
                audioManager.bgMusicSource.enabled = enabled;
                audioManager.menuMusicSource.enabled = !enabled;
                audioManager.BackgroundMusic();
            }
        }
    }
    //Main Menu
    public void PlayBtn()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        isMenuActive = false;
    }

    public void QuitBtn()
    {

        Application.Quit();
    }

    //Pause Menu
    public void ResumeBtn()
    {
        isMenuActive = false;
        Time.timeScale = 1f;
    }

    public void RetryBtn()
    {
        isMenuActive = false;
        SceneManager.LoadScene(0);
    }

    //Volume Menu
    public void SoundBtn()
    {
        soundWindow.SetActive(true);
    }

    public void CloseBtn()
    {
        soundWindow.SetActive(false);
    }

    void UpdateMusicVolume(float volume)
    {
        audioManager.bgMusicSource.volume = musicVolumeSlider.value;
        audioManager.menuMusicSource.volume = musicVolumeSlider.value;

    }

    void UpdateSoundVolume(float volume)
    {
        // Update sound effects volume for each audio source in the list
        foreach (AudioSource source in audioManager.audioSources)
        {
            source.volume = soundVolumeSlider.value;
        }
    }

    public void MainMenuBtn()
    {
        isMenuActive = true;
        mainMenuWindow.SetActive(true);
    }

}
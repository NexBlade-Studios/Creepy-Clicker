using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor;

public class GameManager : MonoBehaviour
{
    // Private variables
    private PlayerController playerController;
    private SpawnManager spawnManager;
    private TitleScreen titleScreen;
    private OptionsMenu optionsMenu;
    private ShopScreen shopScreen;

    private int gemsWon;
    private bool takingAway = false;
    private bool canSetScore = true;
    private bool canSetCurrentScore = true;

    // Public variables
    public GameObject playerIcon;
    public Button restartGame;
    public Button backToTitle;
    public Button quitGame;
    public Button shooter;
    public Slider healthBarIcon;
    public Image gameOverBackground;
    public Image winBackground;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI zombieCountText;
    public TextMeshProUGUI skeletonCountText;
    public TextMeshProUGUI countDownText;
    public TextMeshProUGUI waveNumberText;
    public TextMeshProUGUI gemCountText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI healthIncreaseIcon;
    public TextMeshProUGUI attackSpeedIcon;
    public TextMeshProUGUI moveSpeedIcon;
    public Joystick joystick;
    public AudioClip explosion;
    public AudioClip gemSound;
    public AudioClip playerHurt;
    public AudioClip shoot;
    public AudioClip powerUpSound;
    public AudioClip nextWave;
    public AudioSource gameAudioSource;

    public int timer = 60;
    public int totalTime = 60;
    public int currentScore;
    public int highScore;
    public bool gameIsActive = false;
    public bool enableTimer = true;
    public bool startTimer = false;
    public bool difficultySet = false;
    public float zombieSpeed = 40;
    public float skeletonSpeed = 50;

    void Start()
    {
        // Sets the highscore to the previous highest score recorded
        highScore = PlayerPrefs.GetInt("highScore");

        // References to scripts
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        titleScreen = GameObject.Find("TitleScreen").GetComponent<TitleScreen>();
        optionsMenu = GameObject.Find("OptionsMenu").GetComponent<OptionsMenu>();
        shopScreen = GameObject.Find("ShopScreen").GetComponent<ShopScreen>();

        // Sets a function that is called when each button is clicked
        restartGame.onClick.AddListener(RestartGame);
        backToTitle.onClick.AddListener(RestartGame);
        quitGame.onClick.AddListener(QuitGame);
    }

    void Update()
    {
        // Concatenation in TextMeshPro
        timerText.text = "" + timer;
        scoreText.text = "Score: " + currentScore;
        highScoreText.text = "High Score: " + highScore;

        // Sets variables depending on difficulty
        if (titleScreen.gameDifficulty == 0 && !difficultySet)
        {
            timer = 300;
            totalTime = 300;
            difficultySet = true;
            zombieSpeed = 60;
            skeletonSpeed = 65;
        }

        if (titleScreen.gameDifficulty == 1 && !difficultySet)
        {
            timer = 240;
            totalTime = 240;
            difficultySet = true;
            zombieSpeed = 70;
            skeletonSpeed = 75;
        }

        if (titleScreen.gameDifficulty == 2 && !difficultySet)
        {
            timer = 180;
            totalTime = 180;
            difficultySet = true;
            zombieSpeed = 80;
            skeletonSpeed = 85;
        }

        // Starts the timer if it's enabled, gameisactive and timer can start 
        while (enableTimer && gameIsActive && timer > 0 && !takingAway && startTimer)
        {
            StartCoroutine(Timer());
        }

        // Changed colour of timer depending on the amount of time left
        if (timer <= 10)
        {
            timerText.color = new Color(255, 0, 0);
        }
        else
        {
            timerText.color = new Color(255, 255, 255);
        }

        // Calls functions
        GameOver();
        Win();
    }

    // Displays UI elements present while the game is running
    public void DisplayGameUI()
    {
        zombieCountText.gameObject.SetActive(true);
        skeletonCountText.gameObject.SetActive(true);
        gemCountText.gameObject.SetActive(true);
        healthBarIcon.gameObject.SetActive(true);
        healthIncreaseIcon.gameObject.SetActive(true);
        attackSpeedIcon.gameObject.SetActive(true);
        moveSpeedIcon.gameObject.SetActive(true);
        playerIcon.SetActive(true);
        joystick.gameObject.SetActive(true);
        shooter.gameObject.SetActive(true);
    }

    // Checks if game is over when the player has no health or the timer is 0
    void GameOver()
    {
        if (playerController.playerHealth <= 0 && canSetScore)
        {
            DisplayGameOverUI();
        }

        if (timer <= 0 && canSetScore)
        {
            DisplayGameOverUI();
        }
    }

    // Displays UI elements present when the game is over
    void DisplayGameOverUI()
    {
        SetHighScore();

        timerText.gameObject.SetActive(false);
        optionsMenu.options.gameObject.SetActive(false);
        optionsMenu.musicVolume.gameObject.SetActive(false);
        optionsMenu.masterVolume.gameObject.SetActive(false);
        optionsMenu.background.gameObject.SetActive(false);
        optionsMenu.back.gameObject.SetActive(false);
        backToTitle.gameObject.SetActive(false);
        quitGame.gameObject.SetActive(false);
        playerController.joystick.gameObject.SetActive(false);
        playerController.shoot.gameObject.SetActive(false);

        scoreText.gameObject.SetActive(true);
        highScoreText.gameObject.SetActive(true);
        gameOverBackground.gameObject.SetActive(true);
        gameOverText.gameObject.SetActive(true);
        restartGame.gameObject.SetActive(true);

        gameIsActive = false;

        // Adds the player's end gemCount to the total so it can be used in the shop
        PlayerPrefs.SetInt("totalGems", shopScreen.currency + playerController.gemCount +10000);

        canSetScore = false;
    }

    // Calculates highScore depending on difficulty, enemies killed, wave number and gemCount
    void SetHighScore()
    {
        currentScore = playerController.enemiesKilled * spawnManager.waveNumber;

        if (playerController.gemCount > 0 && canSetCurrentScore)
        { 
            currentScore *= playerController.gemCount;
            canSetCurrentScore = false;
        }

        if (titleScreen.gameDifficulty == 1)
        {
            currentScore *= 2;
        }

        if (titleScreen.gameDifficulty == 2)
        {
            currentScore *= 3;
        }

        if (currentScore > highScore)
        {
            highScore = currentScore;

            PlayerPrefs.SetInt("highScore", highScore);
        }
    }


    // Checks if the player has won using waveNumber and adds the gemsWon to the currency
    void Win()
    {
        if (spawnManager.waveNumber == 6 && spawnManager.enemyCount == 0 && canSetScore)
        {
            if (titleScreen.gameDifficulty == 0)
            {
                gemsWon = 25;
            }

            if (titleScreen.gameDifficulty == 1)
            {
                gemsWon = 50;
            }

            if (titleScreen.gameDifficulty == 2)
            {
                gemsWon = 100;
            }

            shopScreen.currency += gemsWon;
            winText.text = "You Won " + gemsWon + " <sprite=0>";

            PlayerPrefs.SetInt("totalGems", shopScreen.currency);

            DisplayWinUI();

            canSetScore = false;
        }
    }

    // Displays UI elements present when the player has won
    void DisplayWinUI()
    {
        SetHighScore();

        timerText.gameObject.SetActive(false);
        optionsMenu.options.gameObject.SetActive(false);
        optionsMenu.musicVolume.gameObject.SetActive(false);
        optionsMenu.masterVolume.gameObject.SetActive(false);
        optionsMenu.background.gameObject.SetActive(false);
        optionsMenu.back.gameObject.SetActive(false);
        backToTitle.gameObject.SetActive(false);
        quitGame.gameObject.SetActive(false);
        

        scoreText.gameObject.SetActive(true);
        highScoreText.gameObject.SetActive(true);
        winBackground.gameObject.SetActive(true);
        winText.gameObject.SetActive(true);
        restartGame.gameObject.SetActive(true);

        gameIsActive = false;

        // Adds the player's end gemCount to the total so it can be used in the shop
        PlayerPrefs.SetInt("totalGems", shopScreen.currency + playerController.gemCount);
    }

    // Reloads the scene
    void RestartGame()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);
        SceneManager.LoadScene("My Game");
    }

    // Quits the application
    void QuitGame()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);
        Application.Quit();
    }

    // Goes down by 1 every second
    IEnumerator Timer()
    {
        takingAway = true;
        yield return new WaitForSeconds(1);
        timer--;
        takingAway = false;
    }
}

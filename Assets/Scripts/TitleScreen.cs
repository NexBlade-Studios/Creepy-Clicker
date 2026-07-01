using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TitleScreen : MonoBehaviour
{
    // Private variables
    private Camera titleScreenCamera;
    private Camera startScreenCamera;
    private Camera playerCamera;
    private GameManager gameManager;
    private OptionsMenu optionsMenu;
    private ShopScreen shopScreen;
    private CreditsScreen creditsScreen;
    private HowToPlayScreen howToPlayScreen;
    private MusicManager musicManager;

    // Public variables
    public Button startButton;
    public Button back;
    public Button easyDifficulty;
    public Button mediumDifficulty;
    public Button hardDifficulty;
    public Button confirmDifficulty;
    public Image easyIndicator;
    public Image mediumIndicator;
    public Image hardIndicator;
    public Image gameLogo;
    public RawImage minimap;
    public AudioClip click;
    public AudioClip tick;
    public AudioSource UIAudioSource;

    public int gameDifficulty = 3;

    // Start is called before the first frame update
    void Start()
    {
        // References to scripts
        optionsMenu = GameObject.Find("OptionsMenu").GetComponent<OptionsMenu>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        musicManager = GameObject.Find("MusicManager").GetComponent<MusicManager>();
        shopScreen = GameObject.Find("ShopScreen").GetComponent<ShopScreen>();
        creditsScreen = GameObject.Find("CreditsScreen").GetComponent<CreditsScreen>();
        howToPlayScreen = GameObject.Find("HowToPlayScreen").GetComponent<HowToPlayScreen>();
        playerCamera = GameObject.Find("Player Camera").GetComponent<Camera>();
        titleScreenCamera = GameObject.Find("TitleScreen").GetComponentInChildren<Camera>();
        startScreenCamera = GameObject.Find("StartScreen").GetComponentInChildren<Camera>();


        playerCamera.GetComponent<Camera>().enabled = false;
        titleScreenCamera.GetComponent<Camera>().enabled = false;
        startScreenCamera.GetComponent<Camera>().enabled = true;

        // Sets a function that is called when each button is clicked
        startButton.onClick.AddListener(DisplayDifficultyUI);
        easyDifficulty.onClick.AddListener(SetEasyDifficulty);
        mediumDifficulty.onClick.AddListener(SetMediumDifficulty);
        hardDifficulty.onClick.AddListener(SetHardDifficulty);
        confirmDifficulty.onClick.AddListener(StartGame);
        back.onClick.AddListener(optionsMenu.BackToTitle);
    }

    // Displays UI present when choosing difficulty
    void DisplayDifficultyUI()
    {
        UIAudioSource.PlayOneShot(click, 1);

        titleScreenCamera.GetComponent<Camera>().enabled = true;
        startScreenCamera.GetComponent<Camera>().enabled = false;

        startButton.gameObject.SetActive(false);
        easyIndicator.gameObject.SetActive(false);
        mediumIndicator.gameObject.SetActive(false);
        hardIndicator.gameObject.SetActive(false);
        optionsMenu.options.gameObject.SetActive(false);
        shopScreen.shop.gameObject.SetActive(false);
        gameLogo.gameObject.SetActive(false);
        creditsScreen.credits.gameObject.SetActive(false);
        howToPlayScreen.howToPlay.gameObject.SetActive(false);

        back.gameObject.SetActive(true);
        easyDifficulty.gameObject.SetActive(true);
        mediumDifficulty.gameObject.SetActive(true);
        hardDifficulty.gameObject.SetActive(true);
    }

    // Changes cameras, sets gameIsActive ot true and displays the game UI
    void StartGame()
    {
        easyDifficulty.gameObject.SetActive(false);
        mediumDifficulty.gameObject.SetActive(false);
        hardDifficulty.gameObject.SetActive(false);
        easyIndicator.gameObject.SetActive(false);
        mediumIndicator.gameObject.SetActive(false);
        hardIndicator.gameObject.SetActive(false);
        confirmDifficulty.gameObject.SetActive(false);
        back.gameObject.SetActive(false);
        gameLogo.gameObject.SetActive(false);

        optionsMenu.options.gameObject.SetActive(true);
        minimap.gameObject.SetActive(true);

        playerCamera.GetComponent<Camera>().enabled = true;
        titleScreenCamera.GetComponent<Camera>().enabled = false;

        gameManager.DisplayGameUI();
        gameManager.gameIsActive = true;
        musicManager.canPlayMusic = true;
    }

    // Visually sets the difficulty
    void SetEasyDifficulty()
    {
        UIAudioSource.PlayOneShot(click, 1);

        gameManager.difficultySet = false;
        gameDifficulty = 0;

        mediumIndicator.gameObject.SetActive(false);
        hardIndicator.gameObject.SetActive(false);

        easyIndicator.gameObject.SetActive(true);
        confirmDifficulty.gameObject.SetActive(true);
    }
    void SetMediumDifficulty()
    {
        UIAudioSource.PlayOneShot(click, 1);

        gameManager.difficultySet = false;
        gameDifficulty = 1;

        easyIndicator.gameObject.SetActive(false);
        hardIndicator.gameObject.SetActive(false);

        mediumIndicator.gameObject.SetActive(true);
        confirmDifficulty.gameObject.SetActive(true);
    }
    void SetHardDifficulty()
    {
        UIAudioSource.PlayOneShot(click, 1);

        gameManager.difficultySet = false;
        gameDifficulty = 2;

        easyIndicator.gameObject.SetActive(false);
        mediumIndicator.gameObject.SetActive(false);

        hardIndicator.gameObject.SetActive(true);
        confirmDifficulty.gameObject.SetActive(true);
    }
}

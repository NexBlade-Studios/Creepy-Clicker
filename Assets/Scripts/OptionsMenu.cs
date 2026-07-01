using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class OptionsMenu : MonoBehaviour
{
    // Private variables
    private Camera optionsMenuCamera;
    private Camera titleScreenCamera;
    private Camera startScreenCamera;
    private Camera playerCamera;
    private GameManager gameManager;
    private TitleScreen titleScreen;
    private ShopScreen shopScreen;
    private CreditsScreen creditsScreen;
    private HowToPlayScreen howToPlayScreen;

    // Public variables
    public Button options;
    public Button back;
    public Slider musicVolume;
    public Slider masterVolume;
    public Image background;
    public Toggle timerEnableToggle;
    public AudioMixer audioMixer;

    // Start is called before the first frame update
    void Start()
    {
        // Checks if the player has previously set a value for volume, then sets it to that
        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            Load();
        }

        else
        {
            Load();
        }

        // References to scripts
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        titleScreen = GameObject.Find("TitleScreen").GetComponent<TitleScreen>();
        shopScreen = GameObject.Find("ShopScreen").GetComponent<ShopScreen>();
        creditsScreen = GameObject.Find("CreditsScreen").GetComponent<CreditsScreen>();
        howToPlayScreen = GameObject.Find("HowToPlayScreen").GetComponent<HowToPlayScreen>();
        playerCamera = GameObject.Find("Player Camera").GetComponent<Camera>();
        titleScreenCamera = GameObject.Find("TitleScreen").GetComponentInChildren<Camera>();
        startScreenCamera = GameObject.Find("StartScreen").GetComponentInChildren<Camera>();
        optionsMenuCamera = GameObject.Find("OptionsMenu").GetComponentInChildren<Camera>();

        // Sets a function that is called when each button is clicked
        options.onClick.AddListener(DisplayOptionsMenu);
    }

    // Update is called once per frame
    void Update()
    {
        // Checks if the escape key is pressed so that the options menu can be shown
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);
            DisplayOptionsMenu();
        }

        // Checks if the timer is enabled and enables it regardless if hard difficulty is enabled
        if (timerEnableToggle.GetComponent<Toggle>().isOn)
        {
            gameManager.enableTimer = true;
        }
        else if (titleScreen.gameDifficulty == 0)
        {
            gameManager.enableTimer = false;
        }
        else if (titleScreen.gameDifficulty == 1)
        {
            gameManager.enableTimer = false;
        }
        else if (titleScreen.gameDifficulty == 2)
        {
            gameManager.enableTimer = true;
        }
    }

    // Displays UI elements present when options menu is open depending on the camera enabled
    void DisplayOptionsMenu()
    {
        if (startScreenCamera.enabled)
        {
            titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

            optionsMenuCamera.GetComponent<Camera>().enabled = true;
            startScreenCamera.enabled = false;

            titleScreen.startButton.gameObject.SetActive(false);
            titleScreen.easyDifficulty.gameObject.SetActive(false);
            titleScreen.mediumDifficulty.gameObject.SetActive(false);
            titleScreen.hardDifficulty.gameObject.SetActive(false);
            titleScreen.confirmDifficulty.gameObject.SetActive(false);
            options.gameObject.SetActive(false);
            shopScreen.shop.gameObject.SetActive(false);
            titleScreen.gameLogo.gameObject.SetActive(false);
            creditsScreen.credits.gameObject.SetActive(false);
            howToPlayScreen.howToPlay.gameObject.SetActive(false);

            back.gameObject.SetActive(true);
            background.gameObject.SetActive(true);
            musicVolume.gameObject.SetActive(true);
            masterVolume.gameObject.SetActive(true);
            timerEnableToggle.gameObject.SetActive(true);
            gameManager.quitGame.gameObject.SetActive(true);

            back.onClick.RemoveListener(BackToGame);
            back.onClick.AddListener(BackToTitle);      
        }
        else if (playerCamera.enabled)
        {
            titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

            options.gameObject.SetActive(false);
            titleScreen.gameLogo.gameObject.SetActive(false);

            back.gameObject.SetActive(true);
            background.gameObject.SetActive(true);
            musicVolume.gameObject.SetActive(true);
            masterVolume.gameObject.SetActive(true);
            gameManager.quitGame.gameObject.SetActive(true);
            gameManager.backToTitle.gameObject.SetActive(true);

            back.onClick.RemoveListener(BackToTitle);
            back.onClick.AddListener(BackToGame);
        }
    }

    // Displays the title and its UI elements
    public void BackToTitle()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        titleScreenCamera.GetComponent<Camera>().enabled = false;
        optionsMenuCamera.GetComponent<Camera>().enabled = false;
        startScreenCamera.GetComponent<Camera>().enabled = true;

        titleScreen.startButton.gameObject.SetActive(true);
        options.gameObject.SetActive(true);
        shopScreen.shop.gameObject.SetActive(true);
        titleScreen.gameLogo.gameObject.SetActive(true);
        creditsScreen.credits.gameObject.SetActive(true);
        howToPlayScreen.howToPlay.gameObject.SetActive(true);

        titleScreen.back.gameObject.SetActive(false);
        titleScreen.easyDifficulty.gameObject.SetActive(false);
        titleScreen.mediumDifficulty.gameObject.SetActive(false);
        titleScreen.hardDifficulty.gameObject.SetActive(false);
        titleScreen.confirmDifficulty.gameObject.SetActive(false);
        titleScreen.easyIndicator.gameObject.SetActive(false);
        titleScreen.mediumIndicator.gameObject.SetActive(false);
        titleScreen.hardIndicator.gameObject.SetActive(false);
        back.gameObject.SetActive(false);
        background.gameObject.SetActive(false);
        musicVolume.gameObject.SetActive(false);
        masterVolume.gameObject.SetActive(false);
        timerEnableToggle.gameObject.SetActive(false);
        gameManager.quitGame.gameObject.SetActive(false);
        shopScreen.back.gameObject.SetActive(false);
    }

    // Displays the game UI and removes the options menu
    void BackToGame()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        options.gameObject.SetActive(true);

        back.gameObject.SetActive(false);
        background.gameObject.SetActive(false);
        musicVolume.gameObject.SetActive(false);
        masterVolume.gameObject.SetActive(false);
        timerEnableToggle.gameObject.SetActive(false);
        gameManager.backToTitle.gameObject.SetActive(false);
        gameManager.quitGame.gameObject.SetActive(false);
    }

    // Sets the masterVolume in mainAudioMixer
    public void SetMasterVolume(float volume)
    {
        audioMixer.SetFloat("masterVolume", volume);
        SaveMasterVolume();
    }

    // Sets the musicVolume in mainAudioMixer
    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("musicVolume", volume);
        SaveMusicVolume();
    }

    // Loads previous values for volume
    private void Load()
    {
        musicVolume.value = PlayerPrefs.GetFloat("musicVolume");
        masterVolume.value = PlayerPrefs.GetFloat("masterVolume");
    }

    // Saves changes made to masterVolume
    private void SaveMasterVolume()
    {
        PlayerPrefs.SetFloat("masterVolume", masterVolume.value);
    }

    // Saves changes made to musicVolume
    private void SaveMusicVolume()
    {
        PlayerPrefs.SetFloat("musicVolume", musicVolume.value);
    }
}

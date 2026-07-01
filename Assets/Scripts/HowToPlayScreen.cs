using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HowToPlayScreen : MonoBehaviour
{
    // Private variables
    private TitleScreen titleScreen;
    private OptionsMenu optionsMenu;
    private ShopScreen shopScreen;
    private CreditsScreen creditsScreen;

    // Public variables
    public GameObject howToPlayText;
    public Button howToPlay;
    public Button back;
    public Image howToPlayBackground;

    // Start is called before the first frame update
    void Start()
    {
        // References to scripts
        titleScreen = GameObject.Find("TitleScreen").GetComponent<TitleScreen>();
        optionsMenu = GameObject.Find("OptionsMenu").GetComponent<OptionsMenu>();
        shopScreen = GameObject.Find("ShopScreen").GetComponent<ShopScreen>();
        creditsScreen = GameObject.Find("CreditsScreen").GetComponent<CreditsScreen>();

        // Sets a function that is called when each button is clicked
        howToPlay.onClick.AddListener(DisplayHowToPlay);
        back.onClick.AddListener(optionsMenu.BackToTitle);
        back.onClick.AddListener(BackToTitle);
    }

    // Diplays UI elements present on the how to play screen
    void DisplayHowToPlay()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        howToPlay.gameObject.SetActive(false);
        optionsMenu.options.gameObject.SetActive(false);
        shopScreen.shop.gameObject.SetActive(false);
        titleScreen.gameLogo.gameObject.SetActive(false);
        titleScreen.startButton.gameObject.SetActive(false);
        creditsScreen.credits.gameObject.SetActive(false);

        howToPlayBackground.gameObject.SetActive(true);
        howToPlayText.SetActive(true);
        back.gameObject.SetActive(true);
    }

    // Removes UI elements not present in the title
    void BackToTitle()
    {
        howToPlayBackground.gameObject.SetActive(false);
        howToPlayText.SetActive(false);
        back.gameObject.SetActive(false);

        howToPlay.gameObject.SetActive(true);
    }
}

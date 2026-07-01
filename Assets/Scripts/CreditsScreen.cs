using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CreditsScreen : MonoBehaviour
{
    // Private variables
    private TitleScreen titleScreen;
    private OptionsMenu optionsMenu;
    private ShopScreen shopScreen;
    private HowToPlayScreen howToPlayScreen;

    // Public variables
    public Button credits;
    public Button back;
    public Image creditsBackground;
    public TextMeshProUGUI creditsText;
    
    // Start is called before the first frame update
    void Start()
    {
        // References to scripts
        titleScreen = GameObject.Find("TitleScreen").GetComponent<TitleScreen>();
        optionsMenu = GameObject.Find("OptionsMenu").GetComponent<OptionsMenu>();
        shopScreen = GameObject.Find("ShopScreen").GetComponent<ShopScreen>();
        howToPlayScreen = GameObject.Find("HowToPlayScreen").GetComponent<HowToPlayScreen>();

        // Sets a function that is called when each button is clicked
        credits.onClick.AddListener(DisplayCredits);
        back.onClick.AddListener(optionsMenu.BackToTitle);
        back.onClick.AddListener(BackToTitle);
    }

    // Displays UI elements present on the credits screen
    void DisplayCredits()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        credits.gameObject.SetActive(false);
        optionsMenu.options.gameObject.SetActive(false);
        shopScreen.shop.gameObject.SetActive(false);
        titleScreen.gameLogo.gameObject.SetActive(false);
        titleScreen.startButton.gameObject.SetActive(false);
        howToPlayScreen.howToPlay.gameObject.SetActive(false);

        creditsBackground.gameObject.SetActive(true);
        creditsText.gameObject.SetActive(true);
        back.gameObject.SetActive(true);
    }

    // Removes UI elements not present in the title
    void BackToTitle()
    {
        creditsBackground.gameObject.SetActive(false);
        creditsText.gameObject.SetActive(false);
        back.gameObject.SetActive(false);

        credits.gameObject.SetActive(true);
    }
}

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopScreen : MonoBehaviour
{
    // Private variables
    private Camera shopScreenCamera;
    private Camera titleScreenCamera;
    private Camera startScreenCamera;
    private TitleScreen titleScreen;
    private OptionsMenu optionsMenu;
    private CreditsScreen creditsScreen;
    private HowToPlayScreen howToPlayScreen;
    private PlayerController playerController;

    private string item;

    // Public variables
    public GameObject page1;
    public GameObject page2;
    public GameObject areYouSure;
    public Button shop;
    public Button forward;
    public Button backward;
    public Button back;
    public Button defaultPlayer;
    public Button zombiePlayer;
    public Button skeletonPlayer;
    public Button vikingPlayer;
    public Button punkPlayer;
    public Button richPlayer;
    public Button yes;
    public Button no;
    public Image areYouSureBackground;
    public TextMeshProUGUI totalGems;
    public TextMeshProUGUI defaultPlayerText;
    public TextMeshProUGUI zombiePlayerText;
    public TextMeshProUGUI skeletonPlayerText;
    public TextMeshProUGUI vikingPlayerText;
    public TextMeshProUGUI punkPlayerText;
    public TextMeshProUGUI richPlayerText;
    public TextMeshProUGUI areYouSureText;
    public TextMeshProUGUI defaultPlayerIcon;
    public TextMeshProUGUI zombiePlayerIcon;
    public TextMeshProUGUI skeletonPlayerIcon;
    public TextMeshProUGUI vikingPlayerIcon;
    public TextMeshProUGUI punkPlayerIcon;
    public TextMeshProUGUI richPlayerIcon;

    public int currency;

    // Start is called before the first frame update
    void Start()
    {
        // Set the equippedSkin to defaultPlayer if no skin is equipped yet
        if (PlayerPrefs.GetString("equippedSkin") == "")
        {
            PlayerPrefs.SetString("equippedSkin", "defaultPlayer");
        }

        // Sets currency to totalGemss
        currency = PlayerPrefs.GetInt("totalGems");

        // References to scripts
        titleScreenCamera = GameObject.Find("TitleScreen").GetComponentInChildren<Camera>();
        shopScreenCamera = GameObject.Find("ShopScreen").GetComponentInChildren<Camera>();
        startScreenCamera = GameObject.Find("StartScreen").GetComponentInChildren<Camera>();
        zombiePlayerText = zombiePlayer.GetComponentInChildren<TextMeshProUGUI>();
        titleScreen = GameObject.Find("TitleScreen").GetComponent<TitleScreen>();
        optionsMenu = GameObject.Find("OptionsMenu").GetComponent<OptionsMenu>();
        creditsScreen = GameObject.Find("CreditsScreen").GetComponent<CreditsScreen>();
        howToPlayScreen = GameObject.Find("HowToPlayScreen").GetComponent<HowToPlayScreen>();
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();

        // Sets a function that is called when each button is clicked
        shop.onClick.AddListener(DisplayShopScreen);
        forward.onClick.AddListener(DisplayNextScreen);
        backward.onClick.AddListener(DisplayPreviousScreen);
        back.onClick.AddListener(optionsMenu.BackToTitle);
        back.onClick.AddListener(BackToTitle);
        yes.onClick.AddListener(Yes);
        no.onClick.AddListener(No);
        defaultPlayer.onClick.AddListener(EquipDefaultPlayer);
        zombiePlayer.onClick.AddListener(BuyAndEquipZombie);
        skeletonPlayer.onClick.AddListener(BuyAndEquipSkeleton);
        vikingPlayer.onClick.AddListener(BuyAndEquipViking);
        punkPlayer.onClick.AddListener(BuyAndEquipPunk);
        richPlayer.onClick.AddListener(BuyAndEquipRichPlayer);

    }

    // Update is called once per frame
    void Update()
    {
        // Concatenation in TextMeshPro
        totalGems.text = "<sprite=0> " + currency;

        // Calls functions
        ShowEquippedSkin();
    }

    // Displays UI elements present when shop screen is open
    void DisplayShopScreen()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        shopScreenCamera.enabled = true;
        titleScreenCamera.enabled = false;
        startScreenCamera.enabled = false;
        
        shop.gameObject.SetActive(false);
        titleScreen.startButton.gameObject.SetActive(false);
        optionsMenu.options.gameObject.SetActive(false);
        titleScreen.gameLogo.gameObject.SetActive(false);
        creditsScreen.credits.gameObject.SetActive(false);
        howToPlayScreen.howToPlay.gameObject.SetActive(false);

        page1.gameObject.SetActive(true); 
        forward.gameObject.SetActive(true);
        back.gameObject.SetActive(true);
        totalGems.gameObject.SetActive(true);
    }

    // Displays UI elements present on the next screen of the shop
    void DisplayNextScreen()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        page1.SetActive(false);
        forward.gameObject.SetActive(false);
        areYouSure.SetActive(false);

        backward.gameObject.SetActive(true);
        page2.SetActive(true);
    }

    // Displays UI elements present on the previous screen of the shop
    void DisplayPreviousScreen()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        page2.SetActive(false);
        backward.gameObject.SetActive(false);
        areYouSure.SetActive(false);

        forward.gameObject.SetActive(true);
        page1.SetActive(true);
    }

    // Removes UI elements not present in the title
    void BackToTitle()
    {
        page1.gameObject.SetActive(false);
        page2.gameObject.SetActive(false);
        forward.gameObject.SetActive(false);
        backward.gameObject.SetActive(false);
        totalGems.gameObject.SetActive(false);
    }

    // Buying or equipping each skin
    void EquipDefaultPlayer()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        DisableAllSkins();
        PlayerPrefs.SetString("equippedSkin", "defaultPlayer");
        defaultPlayerText.text = "Equipped";
        playerController.defaultPlayerSkin.SetActive(true);
    }

    void BuyAndEquipZombie()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        if (currency > 100 && zombiePlayerText.text != "Equip" && PlayerPrefs.GetString("zombieBought") != "true")
        {
            areYouSure.SetActive(true);
            item = "zombie";
        }
        
        else if (zombiePlayerText.text == "Equip" && PlayerPrefs.GetString("zombieBought") == "true")
        {
            DisableAllSkins();
            playerController.zombiePlayerSkin.SetActive(true);
            PlayerPrefs.SetString("equippedSkin", "zombie");
            zombiePlayerText.text = "Equipped";
        }

        else
        {

        }
    }
    void BuyAndEquipSkeleton()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        if (currency > 100 && skeletonPlayerText.text != "Equip" && PlayerPrefs.GetString("skeletonBought") != "true")
        {
            areYouSure.SetActive(true);
            item = "skeleton";
        }

        else if (skeletonPlayerText.text == "Equip" && PlayerPrefs.GetString("skeletonBought") == "true")
        {
            DisableAllSkins();
            playerController.skeletonPlayerSkin.SetActive(true);
            PlayerPrefs.SetString("equippedSkin", "skeleton");
            skeletonPlayerText.text = "Equipped";
        }

        else
        {

        }
    }

    void BuyAndEquipViking()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        if (currency > 500 && vikingPlayerText.text != "Equip" && PlayerPrefs.GetString("vikingBought") != "true")
        {
            areYouSure.SetActive(true);
            item = "viking";
        }

        else if (vikingPlayerText.text == "Equip" && PlayerPrefs.GetString("vikingBought") == "true")
        {
            DisableAllSkins();
            playerController.vikingPlayerSkin.SetActive(true);
            PlayerPrefs.SetString("equippedSkin", "viking");
            vikingPlayerText.text = "Equipped";
        }

        else
        {

        }
    }

    void BuyAndEquipPunk()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        if (currency > 500 && punkPlayerText.text != "Equip" && PlayerPrefs.GetString("punkBought") != "true")
        {
            areYouSure.SetActive(true);
            item = "punk";
        }

        else if (punkPlayerText.text == "Equip" && PlayerPrefs.GetString("punkBought") == "true")
        {
            DisableAllSkins();
            playerController.punkPlayerSkin.SetActive(true);
            PlayerPrefs.SetString("equippedSkin", "punk");
            punkPlayerText.text = "Equipped";
        }

        else
        {

        }
    }

    void BuyAndEquipRichPlayer()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        if (currency > 1000 && richPlayerText.text != "Equip" && PlayerPrefs.GetString("richPlayerBought") != "true")
        {
            areYouSure.SetActive(true);
            item = "richPlayer";
        }

        else if (richPlayerText.text == "Equip" && PlayerPrefs.GetString("richPlayerBought") == "true")
        {
            DisableAllSkins();
            playerController.richPlayerSkin.SetActive(true);
            PlayerPrefs.SetString("equippedSkin", "richPlayer");
            richPlayerText.text = "Equipped";
        }

        else
        {

        }
    }

    // Buys the skin if yes is pressed
    void Yes()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        areYouSure.SetActive(false);

        if (item == "zombie")
        {
            zombiePlayerText.text = "Equip";
            currency -= 100;
            PlayerPrefs.SetInt("totalGems", currency);
            PlayerPrefs.SetString("zombieBought", "true");
        }

        if (item == "skeleton")
        {
            skeletonPlayerText.text = "Equip";
            currency -= 100;
            PlayerPrefs.SetInt("totalGems", currency);
            PlayerPrefs.SetString("skeletonBought", "true");
        }

        if (item == "viking")
        {
            vikingPlayerText.text = "Equip";
            currency -= 500;
            PlayerPrefs.SetInt("totalGems", currency);
            PlayerPrefs.SetString("vikingBought", "true");
        }

        if (item == "punk")
        {
            punkPlayerText.text = "Equip";
            currency -= 500;
            PlayerPrefs.SetInt("totalGems", currency);
            PlayerPrefs.SetString("punkBought", "true");
        }

        if (item == "richPlayer")
        {
            richPlayerText.text = "Equip";
            currency -= 1000;
            PlayerPrefs.SetInt("totalGems", currency);
            PlayerPrefs.SetString("richPlayerBought", "true");
        }
    }

    // Removes areYouSure if no is pressed
    void No()
    {
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.click, 1);

        areYouSure.SetActive(false);
    }

    // Disables all skins, their icons changes the states of their buttons
    void DisableAllSkins()
    {
        playerController.defaultPlayerSkin.SetActive(false);
        playerController.zombiePlayerSkin.SetActive(false);
        playerController.skeletonPlayerSkin.SetActive(false);
        playerController.vikingPlayerSkin.SetActive(false);
        playerController.punkPlayerSkin.SetActive(false);
        playerController.richPlayerSkin.SetActive(false);

        defaultPlayer.interactable = true;
        zombiePlayer.interactable = true;
        skeletonPlayer.interactable = true;
        vikingPlayer.interactable = true;
        punkPlayer.interactable = true;
        richPlayer.interactable = true;

        defaultPlayerIcon.gameObject.SetActive(false);
        zombiePlayerIcon.gameObject.SetActive(false);
        skeletonPlayerIcon.gameObject.SetActive(false);
        vikingPlayerIcon.gameObject.SetActive(false);
        punkPlayerIcon.gameObject.SetActive(false);
        richPlayerIcon.gameObject.SetActive(false);

        defaultPlayerText.text = "Equip";
        if (PlayerPrefs.GetString("zombieBought") == "true")
        {
            zombiePlayerText.text = "Equip";
        }
        if (PlayerPrefs.GetString("skeletonBought") == "true")
        {
            skeletonPlayerText.text = "Equip";
        }
        if (PlayerPrefs.GetString("vikingBought") == "true")
        {
            vikingPlayerText.text = "Equip";
        }
        if (PlayerPrefs.GetString("punkBought") == "true")
        {
            punkPlayerText.text = "Equip";
        }
        if (PlayerPrefs.GetString("richPlayerBought") == "true")
        {
            richPlayerText.text = "Equip";
        }
    }

    // Shows the currently equipped skin
    void ShowEquippedSkin()
    {
        if (PlayerPrefs.GetString("equippedSkin") == "defaultPlayer")
        {
            DisableAllSkins();
            playerController.defaultPlayerSkin.SetActive(true);
            defaultPlayerIcon.gameObject.SetActive(true);
            defaultPlayerText.text = "Equipped";
            defaultPlayer.interactable = false;
        }

        if (PlayerPrefs.GetString("equippedSkin") != "defaultPlayer")
        {
            defaultPlayerText.text = "Equip";
        }

        if (PlayerPrefs.GetString("equippedSkin") == "zombie")
        {
            DisableAllSkins();
            playerController.zombiePlayerSkin.SetActive(true);
            zombiePlayerIcon.gameObject.SetActive(true);
            zombiePlayerText.text = "Equipped";
            zombiePlayer.interactable = false;
        }

        if (PlayerPrefs.GetString("zombieBought") == "true" && PlayerPrefs.GetString("equippedSkin") != "zombie")
        {
            zombiePlayerText.text = "Equip";
        }

        if (PlayerPrefs.GetString("equippedSkin") == "skeleton")
        {
            DisableAllSkins();
            playerController.skeletonPlayerSkin.SetActive(true);
            skeletonPlayerIcon.gameObject.SetActive(true);
            skeletonPlayerText.text = "Equipped";
            skeletonPlayer.interactable = false;
        }

        if (PlayerPrefs.GetString("skeletonBought") == "true" && PlayerPrefs.GetString("equippedSkin") != "skeleton")
        {
            skeletonPlayerText.text = "Equip";
        }

        if (PlayerPrefs.GetString("equippedSkin") == "viking")
        {
            DisableAllSkins();
            playerController.vikingPlayerSkin.SetActive(true);
            vikingPlayerIcon.gameObject.SetActive(true);
            vikingPlayerText.text = "Equipped";
            vikingPlayer.interactable = false;
        }

        if (PlayerPrefs.GetString("vikingBought") == "true" && PlayerPrefs.GetString("equippedSkin") != "viking")
        {
            vikingPlayerText.text = "Equip";
        }

        if (PlayerPrefs.GetString("equippedSkin") == "punk")
        {
            DisableAllSkins();
            playerController.punkPlayerSkin.SetActive(true);
            punkPlayerIcon.gameObject.SetActive(true);
            punkPlayerText.text = "Equipped";
            punkPlayer.interactable = false;
        }

        if (PlayerPrefs.GetString("punkBought") == "true" && PlayerPrefs.GetString("equippedSkin") != "punk")
        {
            punkPlayerText.text = "Equip";
        }

        if (PlayerPrefs.GetString("equippedSkin") == "richPlayer")
        {
            DisableAllSkins();
            playerController.richPlayerSkin.SetActive(true);
            richPlayerIcon.gameObject.SetActive(true);
            richPlayerText.text = "Equipped";
            richPlayer.interactable = false;
        }

        if (PlayerPrefs.GetString("richPlayerBought") == "true" && PlayerPrefs.GetString("equippedSkin") != "richPlayer")
        {
            richPlayerText.text = "Equip";
        }
    }
}

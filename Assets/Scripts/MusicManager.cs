using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private GameManager gameManager;
    private TitleScreen titleScreen;
    private ShopScreen shopScreen;

    private string currentTrack;
    
    public AudioClip titleTheme;
    public AudioClip mainTheme;
    public AudioClip vikingTheme;
    public AudioClip punkTheme;
    public AudioClip richPlayerTheme;
    public AudioSource musicAudioSource;

    public bool canPlayMusic = false;
    
    // Start is called before the first frame update
    void Start()
    {
        // References to scripts
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        titleScreen = GameObject.Find("TitleScreen").GetComponent<TitleScreen>();
        shopScreen = GameObject.Find("ShopScreen").GetComponent<ShopScreen>();
    }

    // Update is called once per frame
    void Update()
    {
        // Randomly plays music depending on the skins bought
        if (canPlayMusic)
        {
            int random;
            random = Random.Range(0, 4);

            if (PlayerPrefs.GetString("vikingBought") == "true" && random == 0)
            {
                canPlayMusic = false;
                musicAudioSource.Stop();
                musicAudioSource.PlayOneShot(vikingTheme);
                StartCoroutine(VikingThemeWaitTime());
            }

            else if (PlayerPrefs.GetString("punkBought") == "true" && random == 1)
            {
                canPlayMusic = false;
                musicAudioSource.Stop();
                musicAudioSource.PlayOneShot(punkTheme);
                StartCoroutine(PunkThemeWaitTime());
            }

            else if (PlayerPrefs.GetString("richPlayerBought") == "true" && random == 2)
            {
                canPlayMusic = false;
                musicAudioSource.Stop();
                musicAudioSource.PlayOneShot(richPlayerTheme);
                StartCoroutine(RichPlayerThemeWaitTime());
            }

            else if (random == 3)
            {
                canPlayMusic = false;
                musicAudioSource.Stop();
                musicAudioSource.PlayOneShot(mainTheme);
                StartCoroutine(MainThemeWaitTime());
            }
        }
    }

    // Checks how long to wait till the next song
    IEnumerator VikingThemeWaitTime()
    {
        yield return new WaitForSeconds(vikingTheme.length);
        canPlayMusic = true;
    }
    IEnumerator PunkThemeWaitTime()
    {
        yield return new WaitForSeconds(punkTheme.length);
        canPlayMusic = true;
    }
    IEnumerator RichPlayerThemeWaitTime()
    {
        yield return new WaitForSeconds(richPlayerTheme.length);
        canPlayMusic = true;
    }

    IEnumerator MainThemeWaitTime()
    {
        yield return new WaitForSeconds(mainTheme.length);
        canPlayMusic = true;
    }
}

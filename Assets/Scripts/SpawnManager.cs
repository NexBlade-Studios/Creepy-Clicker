using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpawnManager : MonoBehaviour
{
    // Private variables
    private GameManager gameManager;
    private TitleScreen titleScreen;

    [SerializeField] private int countDown = 3;
    [SerializeField] private int zombieCount;
    [SerializeField] private int skeletonCount;
    private int smallEnemyNumber = 6;
    private int largeEnemyNumber = 3;
    private int powerupNumber = 3;
    private int gemNumber = 5;
    [SerializeField] private bool canCountDown = true;
    [SerializeField] private bool canSpawn = true;
    private float spawnRange = 50.0f;

    // Public variables
    public GameObject[] prefabs;
    public TextMeshProUGUI zombieCountText;
    public TextMeshProUGUI skeletonCountText;
    public TextMeshProUGUI countDownText;
    public TextMeshProUGUI waveNumberText;

    public int enemyCount;
    public int waveNumber = 1;


    void Start()
    {
        // References to scripts
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        titleScreen = GameObject.Find("TitleScreen").GetComponent<TitleScreen>();
    }

    // Update is called once per frame
    void Update()
    {
        // Calls SpawnNewWave
        if (enemyCount == 0 && waveNumber <= 5 && countDown == 3 && gameManager.gameIsActive)
        {
            SpawnNewWave();
        }

        // Counts number of enemies
        enemyCount = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
        zombieCount = GameObject.FindGameObjectsWithTag("Zombie").Length;
        skeletonCount = GameObject.FindGameObjectsWithTag("Skeleton").Length;

        // Concatenation in TextMeshPro
        zombieCountText.text = "<sprite=0> " + zombieCount;
        skeletonCountText.text = "<sprite=1> " + skeletonCount;
        countDownText.text = "" + countDown;
        waveNumberText.text = "WAVE " + waveNumber;
    }

    // Generates the enemy spawn pos according to bounds
    private Vector3 GenerateSpawnPos(float objectHeight)
    {
        float SpawnPosX = Random.Range(-spawnRange, spawnRange);
        float SpawnPosZ = Random.Range(-spawnRange, spawnRange);
        Vector3 randomPos = new Vector3(SpawnPosX, objectHeight, SpawnPosZ);
        return randomPos;
    }

    // Spawns enemies depending on the number in each wave
    void SpawnWave()
    {
        if (canSpawn)
        {
            for (int i = 0; i < smallEnemyNumber; i++)
            {
                Instantiate(prefabs[0], GenerateSpawnPos(0), prefabs[0].transform.rotation);
            }

            for (int i = 0; i < largeEnemyNumber; i++)
            {
                Instantiate(prefabs[1], GenerateSpawnPos(0), prefabs[1].transform.rotation);
            }

            for (int i = 0; i < powerupNumber; i++)
            {
                Instantiate(prefabs[2], GenerateSpawnPos(0.5f), prefabs[2].transform.rotation);
            }

            for (int i = 0; i < gemNumber; i++)
            {
                Instantiate(prefabs[3], GenerateSpawnPos(0.5f), prefabs[3].transform.rotation);
            }

            smallEnemyNumber += 6;
            largeEnemyNumber += 6;
            powerupNumber += 3;
            gemNumber += 5;
        }
    }
    
    // Starts the Coroutines before enemies spawn
    void SpawnNewWave()
    {
        canSpawn = false;
        StartCoroutine(SpawnCountDownRoutine());
        if (canCountDown && enemyCount == 0 && waveNumber <= 5)
        {
            StartCoroutine(CountDown());
            canCountDown = false;
        }
    }

    // Spawns enemies and items if no enemies are in the scene
    IEnumerator SpawnCountDownRoutine()
    {
        yield return new WaitForSeconds(4);
        canSpawn = true;
        if (enemyCount == 0 && waveNumber <= 5 && countDown == 0)
        {
            SpawnWave();
            waveNumber++;
            countDown = 3;
        }
    }

    // Counts down till SpawnWave is called
    IEnumerator CountDown()
    {
        gameManager.timerText.gameObject.SetActive(false);
        waveNumberText.gameObject.SetActive(true);
        countDownText.gameObject.SetActive(false);
        gameManager.gameAudioSource.PlayOneShot(gameManager.nextWave, 5);
        yield return new WaitForSeconds(1);

        waveNumberText.gameObject.SetActive(false);
        titleScreen.UIAudioSource.PlayOneShot(titleScreen.tick, 10);
        countDownText.gameObject.SetActive(true);

        while (countDown > 0 && enemyCount == 0 && waveNumber <= 5 && gameManager.gameIsActive)
        {
            yield return new WaitForSeconds(1);
            countDown--;
            titleScreen.UIAudioSource.PlayOneShot(titleScreen.tick, 10);
        }

        countDownText.gameObject.SetActive(false);
        if (gameManager.enableTimer)
        {
            gameManager.timerText.gameObject.SetActive(true);
        }
        gameManager.timer = gameManager.totalTime;
        gameManager.startTimer = true;

        yield return new WaitForSeconds(1);
        canCountDown = true;
    }
}

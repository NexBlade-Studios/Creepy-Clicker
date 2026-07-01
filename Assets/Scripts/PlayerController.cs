using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    // Private variables
    private GameManager gameManager;
    private Rigidbody rb;

    [SerializeField] private float maxHealth = 100;

    private int powerupEffect;
    private int previousPowerupEffect;
    private bool powerupActive = false;
    private bool canShoot = true;
    private float speed = 7.0f;
    private float launchSpeed = 0.25f;
    private float bound = 52f;

    // Public variables
    public GameObject projectileSpawnPoint;
    public GameObject projectilePrefab;
    public GameObject coinPrefab;
    public GameObject defaultPlayerSkin;
    public GameObject zombiePlayerSkin;
    public GameObject skeletonPlayerSkin;
    public GameObject vikingPlayerSkin;
    public GameObject punkPlayerSkin;
    public GameObject richPlayerSkin;
    public Button shoot;
    public Slider slider;
    public Image sliderFill;
    public TextMeshProUGUI gemCountText;
    public TextMeshProUGUI healthIncreaseIndicator;
    public TextMeshProUGUI attackSpeedIndicator;
    public TextMeshProUGUI moveSpeedIndicator;
    public FixedJoystick joystick;
    public Vector3 move;

    public int enemiesKilled = 0;
    public int gemCount = 0;
    public static bool pointerDown = false;
    public float playerHealth;

    // Start is called before the first frame update
    void Start()
    {
        // References to scripts
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        rb = gameObject.GetComponent<Rigidbody>();

        // Sets playerHealth as the maxHealth
        playerHealth = maxHealth;

        // Sets a function that is called when each button is clicked
        shoot.onClick.AddListener(LaunchProjectile);
    }

    // Update is called once per frame
    void Update()
    {
        // Sets the health bar to playerHealth
        slider.value = playerHealth;

        // Sets playerHealth to maxHealth if it goes over it
        if (playerHealth > maxHealth)
        {
            playerHealth = maxHealth;
        }

        // Changes the colour of the health bar depending on playerHealth
        if (playerHealth <= 25)
        {
            sliderFill.color = new Color(1f, 0.3f, 0.3f);
        }

        if (playerHealth > 25 && playerHealth <= 75)
        {
            sliderFill.color = new Color(1f, 0.5f, 0.02f);
        }

        if (playerHealth > 75)
        {
            sliderFill.color = new Color(0.2f, 0.8f, 0.5f);
        }
    }

    private void FixedUpdate()
    {
        if (pointerDown && gameManager.gameIsActive)
        {
            rb.linearVelocity = Vector3.zero;
        }

        else if (gameManager.gameIsActive)
        {
            rb.MovePosition(rb.position + speed * Time.deltaTime * move);
        }

        // Calls functions if gameIsActive
        if (gameManager.gameIsActive)
        {
            MovePlayer();
            PowerUp();

            // Concatenation in TextMeshPro
            gemCountText.text = "<sprite=0> " + gemCount;
        }

        // ConstrainPlayerPosition();
    }

    // Moves the player based on joystick input
    void MovePlayer()
    {
        move.x = joystick.Horizontal;
        move.z = joystick.Vertical;

        float hAxis = move.x;
        float vAxis = move.z;
        float zAxis = Mathf.Atan2(hAxis, vAxis) * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0f, zAxis, 0f);
    }

    // Prevents the player from leaving the scene
    void ConstrainPlayerPosition()
    {
        if (transform.position.z >= bound)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, bound-0.1f);
            rb.linearVelocity = Vector3.zero;
        }
        else if (transform.position.z <= -bound)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -bound+0.1f);
            rb.linearVelocity = Vector3.zero;
        }

        if (transform.position.x >= bound)
        {
            transform.position = new Vector3(bound-0.1f, transform.position.y, transform.position.z);
            rb.linearVelocity = Vector3.zero;
        }
        else if (transform.position.x <= -bound)
        {
            transform.position = new Vector3(-bound + 0.1f, transform.position.y, transform.position.z);
            rb.linearVelocity = Vector3.zero;
        }
    }

    // Creates a new projectile prefab and spawns it at projectileSpawnPoint if space is pressed
    void LaunchProjectile()
    {
        if (canShoot)
        {
            canShoot = false;
            gameManager.gameAudioSource.PlayOneShot(gameManager.shoot, 1);
            if (PlayerPrefs.GetString("equippedSkin") != "richPlayer")
            {
                Instantiate(projectilePrefab, projectileSpawnPoint.transform.position, projectileSpawnPoint.transform.rotation);
            }
            else
            {
                Instantiate(coinPrefab, projectileSpawnPoint.transform.position, projectileSpawnPoint.transform.rotation); ;
            }
            StartCoroutine(ProjectileCountdownRoutine());
        }
    }

    // Gives a random powerupEffect and starts a timer that shows when the effect had finished
    void PowerUp()
    {
        if (powerupActive)
        {
            powerupEffect = Random.Range(0, 3);

            if (powerupEffect == 0 && previousPowerupEffect != 0)
            {
                playerHealth += 20;
                powerupEffect = 0;
                StartCoroutine(HealthIncreaseCountdownRoutine());
                previousPowerupEffect = 0;
                powerupActive = false;
                healthIncreaseIndicator.gameObject.SetActive(true);
            }

            if (powerupEffect == 1 && previousPowerupEffect != 1)
            {
                launchSpeed = 0.05f;
                powerupEffect = 0;
                StartCoroutine(AttackSpeedCountdownRoutine());
                previousPowerupEffect = 1;
                powerupActive = false;
                attackSpeedIndicator.gameObject.SetActive(true);
            }

            if (powerupEffect == 2 && previousPowerupEffect != 2)
            {
                speed = 14;
                powerupEffect = 0;
                StartCoroutine(MoveSpeedCountdownRoutine());
                previousPowerupEffect = 2;
                powerupActive = false;
                moveSpeedIndicator.gameObject.SetActive(true);
            }
        }
    }

    // Checks if the player has picked up an item
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Power-Up"))
        {
            powerupActive = true;
            Destroy(other.gameObject);
            gameManager.gameAudioSource.PlayOneShot(gameManager.powerUpSound, 1);
        }

        if (other.gameObject.CompareTag("Gem"))
        {
            gemCount++;
            Destroy(other.gameObject);
            gameManager.gameAudioSource.PlayOneShot(gameManager.gemSound, 5);
        }
    }

    // Ensures that playerHealth is within 0 and 100
    public void UpdatePlayerHealth(float mod)
    {
        playerHealth += mod;

        if (playerHealth < 0f)
        {
            playerHealth = 0f;
        }
    }

    // Measures how long the powerup lasts
    IEnumerator HealthIncreaseCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        powerupActive = false;
        healthIncreaseIndicator.gameObject.SetActive(false);
    }
    IEnumerator AttackSpeedCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        launchSpeed = 0.25f;
        powerupActive = false;
        attackSpeedIndicator.gameObject.SetActive(false);
    }

    IEnumerator MoveSpeedCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        speed = 7.0f;
        powerupActive = false;
        moveSpeedIndicator.gameObject.SetActive(false);
    }

    // Stops users from spamming projectiles
    IEnumerator ProjectileCountdownRoutine()
    {
        yield return new WaitForSeconds(launchSpeed);
        canShoot = true;
    }
}

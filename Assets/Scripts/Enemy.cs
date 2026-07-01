using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Private variables
    private GameObject player;
    private Rigidbody enemyRb;
    private GameManager gameManager;
    private PlayerController playerController;

    private bool followingPlayer;
    private bool hasBeenShot;
    private float canAttack;

    // Public variables
    public ParticleSystem explosionParticle;

    public int enemyHealth;
    public float attackSpeed;
    public float attackDamage;
    
    // Start is called before the first frame update
    void Start()
    {
        // Resets canAttack so that the enemy doesn't constantly attack
        canAttack = 0f;

        // References to scripts
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
        playerController = player.GetComponent<PlayerController>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // LateUpdate is called once per frame after Update
    void FixedUpdate()
    {
        // Only moves enemy if gameIsActive
        if (gameManager.gameIsActive)
        {
            MoveEnemy();
        }

        // Destroys enemy if health is 0 and adds to enemiesKilled
        if (enemyHealth == 0 && gameManager.gameIsActive)
        {
            gameManager.gameAudioSource.PlayOneShot(gameManager.explosion, 1);

            Instantiate(explosionParticle, gameObject.transform.position, explosionParticle.transform.rotation);
            Destroy(gameObject);

            playerController.enemiesKilled += 1;
        }
    }

    // Moves the enemy in the direction of the player depending on their speed
    void MoveEnemy()
    {
        if (followingPlayer && gameObject.CompareTag("Zombie") && hasBeenShot != true)
        {
            enemyRb.AddForce((player.transform.position - transform.position).normalized * gameManager.zombieSpeed);
        }

        if (followingPlayer && gameObject.CompareTag("Skeleton") && hasBeenShot != true)
        {
            enemyRb.AddForce((player.transform.position - transform.position).normalized * gameManager.skeletonSpeed);
        }

        // Makes the enemy look at the player
        transform.LookAt(player.transform);
    }

    // Checks if a projectile has collided with the player and decreases health
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            hasBeenShot = true;
            enemyRb.AddForce(Vector3.back * 5000);
            enemyHealth--;
            hasBeenShot = false;
        }
    }

    // Uses box colliders to check if the enemy is in the player's view
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("EnemyStopTrigger"))
        {
            followingPlayer = false;
        }

        if (other.gameObject.CompareTag("EnemyFollowTrigger"))
        {
            followingPlayer = true;
        }

        // Allows the enemy to attack relative to the frame rate
        else
        {
            canAttack += Time.deltaTime;
        }
    }

    // Uses box collides to check if the enemy can follow the player
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("EnemyStopTrigger"))
        {
            followingPlayer = true;
        }

        if (other.gameObject.CompareTag("EnemyFollowTrigger"))
        {
            followingPlayer = false;
        }
    }

    // Checks if the enemy canAttack
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("EnemyStopTrigger"))
        {
            // Resets canAttack so that the enemy doesn't constantly attack
            if (attackSpeed <= canAttack && gameManager.gameIsActive)
            {
                playerController.UpdatePlayerHealth(-attackDamage);

                gameManager.gameAudioSource.PlayOneShot(gameManager.playerHurt, 1);

                canAttack = 0f;
            }

            else
            {
                canAttack += Time.deltaTime;
            }
        }
    }
}

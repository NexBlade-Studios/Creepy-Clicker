using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    // Private variables
    private readonly float bound = 54.0f;

    // Update is called once per frame
    void Update()
    {
        // Destroys projectiles if they are out of bounds
        if (gameObject.CompareTag("Projectile") && transform.position.x > bound)
        {
            Destroy(gameObject);
        }

        if (gameObject.CompareTag("Projectile") && transform.position.x < -bound)
        {
            Destroy(gameObject);
        }

        if (gameObject.CompareTag("Projectile") && transform.position.z > bound)
        {
            Destroy(gameObject);
        }

        if (gameObject.CompareTag("Projectile") && transform.position.z < -bound)
        {
            Destroy(gameObject);
        }
    }

    // Destroys projectiles that collide with an enemy
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Zombie"))
        {
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Skeleton"))
        {
            Destroy(gameObject);
        }
    }

    // Destroys projectiles that exit the follow range
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("EnemyFollowTrigger"))
        {
            Destroy(gameObject);
        }
    }

}

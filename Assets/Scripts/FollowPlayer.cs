using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class FollowPlayer : MonoBehaviour
{
    // Public variables
    public float objectHeight;
    public float xOffset;
    public float zOffset;

    // Private variables
    private GameObject player;
    private Quaternion playerYRotation;

    // Start is called before the first frame update
    void Start()
    {
        // Finds the gameobject named player
        player = GameObject.Find("Player");
    }

    // LateUpdate is called once after every frame
    void Update()
    {
        // Sets Vectors and Quaternions to follow rotation and position of the player
        playerYRotation = new Quaternion(transform.rotation.x, player.transform.rotation.y, transform.rotation.z, player.transform.rotation.w);
        transform.position = new Vector3(player.transform.position.x + xOffset, objectHeight, player.transform.position.z + zOffset);
        
        // Checks which objects need to be rotated using tags
        if (gameObject.CompareTag("ProjectileSpawnPoint"))
        {
            transform.rotation = playerYRotation;
        }
        else if (gameObject.CompareTag("LightRotationPoint"))
        {
            transform.rotation = playerYRotation;
        }
        else if (gameObject.CompareTag("EnemyStopTrigger"))
        {
            transform.rotation = playerYRotation;
        }
    }
}

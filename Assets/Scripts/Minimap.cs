using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minimap : MonoBehaviour
{
    // Public variables
    public Transform player;

    // LateUpdate is called once per frame after Update
    void LateUpdate()
    {
        // Sets the position of the minimap camera relative to the player pos
        Vector3 newPosition = player.position;
        newPosition.y = transform.position.y;
        transform.position = newPosition;
    }
}

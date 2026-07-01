using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateInACircle : MonoBehaviour
{
    // Private variables
    private GameManager gameManager;

    // Public variables
    public float rotationsPerFrame;
    
    // Start is called before the first frame update
    void Start()
    {
        // References to scripts
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // Rotates objects if gameIsActive
        if (gameManager.gameIsActive)
        {
            transform.Rotate(0, rotationsPerFrame, 0);
        }
    }
}

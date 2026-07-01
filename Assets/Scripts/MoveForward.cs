using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveForward : MonoBehaviour
{
    // Public variables
    public float speed = 40.0f;

    // Private variables
    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        // References to scripts
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // Moves the gameobject forward while gameIsActive
        if (gameManager.gameIsActive)
        {
            transform.Translate(speed * Time.deltaTime * Vector3.forward);
        }
    }
}

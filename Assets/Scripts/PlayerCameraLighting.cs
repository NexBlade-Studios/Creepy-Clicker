using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCameraLighting : MonoBehaviour
{
    // Private variables
    [SerializeField] private Light limelight;

    // OnPreCull is called before a camera culls the scene
    private void OnPreCull()
    {
        limelight.enabled = false;
    }
    
    // OnPostRender is called before a camera starts rendering the scene
    private void OnPreRender()
    {
        limelight.enabled = false;
    }

    // OnPostRender is called after a camera finished rendering the scene
    private void OnPostRender()
    {
        limelight.enabled = true;
    }
}

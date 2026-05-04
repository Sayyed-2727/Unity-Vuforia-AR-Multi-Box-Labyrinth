using UnityEngine;

public class Gravity_AR : MonoBehaviour
{
    public Camera ARCamera;

    [Header("Gravity Settings")]
    [Range(1f, 15f)]
    public float gravityStrength = 3f;  

    void Update()
    {
        // Apply controlled gravity based on camera tilt
        // Lower gravityStrength = slower ball movement
        Physics.gravity = ARCamera.transform.forward * gravityStrength;
    }
}

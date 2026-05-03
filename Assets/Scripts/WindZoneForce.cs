using UnityEngine;

public class WindZoneForce : MonoBehaviour
{
    [Header("Wind Settings")]
    public Vector3 windDirection = Vector3.right;   // Dirección del empuje
    public float windStrength = 5f;                 // Intensidad del viento

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Esfera"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(windDirection.normalized * windStrength, ForceMode.Force);
            }
        }
    }
}

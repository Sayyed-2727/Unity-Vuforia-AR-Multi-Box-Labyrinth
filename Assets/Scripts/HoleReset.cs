using UnityEngine;

public class HoleReset : MonoBehaviour
{
    [Header("Respawn Settings")]
    public Transform respawnPoint;   // Punto donde reaparece la bola

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Esfera"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            if (respawnPoint != null)
            {
                other.transform.position = respawnPoint.position;
            }

            Debug.Log("La bola cayó en un agujero. Reiniciando posición.");
        }
    }
}

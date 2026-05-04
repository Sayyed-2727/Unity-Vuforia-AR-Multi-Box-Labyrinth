using UnityEngine;
using System.Collections;

public class BolaController : MonoBehaviour
{
    public int monedas = 0;
    [Header("Sonido Moneda")]
    public AudioClip sonidoMoneda;
    private Rigidbody rb;
    private AudioSource audioSource;
    Vector3 initialPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        initialPosition = transform.position;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }
    }


    public void enableRigidbody(bool enable)
    {
        Debug.Log("[BolaController] enableRigidbody → " + enable);

        rb.constraints = enable ? RigidbodyConstraints.None : RigidbodyConstraints.FreezeAll;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Meta"))
        {
            Debug.Log("[BolaController] Meta alcanzada!\n\nHas recogido " + monedas + " monedas.");
        }
        else if (other.CompareTag("moneda"))
        {
            monedas++;

            if (sonidoMoneda != null && audioSource != null)
                audioSource.PlayOneShot(sonidoMoneda);

            other.gameObject.SetActive(false);
            Debug.Log("[BolaController] Moneda recogida! Total: " + monedas);
        }
        else if(other.CompareTag("Enemy"))
        {
            Debug.Log("[BolaController] You've hit an enemy. Reiniciando posición.");

            rb.position = initialPosition;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

        }
    }
}

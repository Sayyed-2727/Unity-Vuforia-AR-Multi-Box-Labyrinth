using UnityEngine;

public class BolaController : MonoBehaviour
{
    public int monedas = 0;

    [Header("Sonido Moneda")]
    public AudioClip sonidoMoneda;

    private Rigidbody rb;
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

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

            other.gameObject.SetActive(false); // Desactiva solo esa moneda
            Debug.Log("[BolaController] Moneda recogida! Total: " + monedas);
        }
    }
}

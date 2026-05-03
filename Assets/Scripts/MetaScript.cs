using UnityEngine;
using TMPro; 

public class MetaScript : MonoBehaviour
{
    [Header("Referencia al texto de notificación")]
    public TextMeshProUGUI textoVictoria;

    [Header("Sonido de victoria (opcional)")]
    public AudioClip sonidoVictoria;

    private AudioSource audioSource;
    private bool metaAlcanzada = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Ensure there is an AudioSource on this object
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f; // 2D sound
        }

        if (textoVictoria != null)
        {
            textoVictoria.gameObject.SetActive(false); // oculto al inicio
        }
        else
        {
            Debug.LogWarning("MetaScript: TextoVictoria no está asignado en el Inspector.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Comprueba que es la esfera la que entra
        if (other.CompareTag("Esfera") && !metaAlcanzada)
        {
            metaAlcanzada = true;
            MostrarVictoria();
        }
    }

    private void MostrarVictoria()
    {
        // Mostrar texto
        if (textoVictoria != null)
        {
            textoVictoria.gameObject.SetActive(true);
            textoVictoria.text = "¡¡NIVEL COMPLETADO!!";
        }

        // Reproducir sonido
        if (sonidoVictoria != null && audioSource != null)
            audioSource.PlayOneShot(sonidoVictoria);

        Debug.Log("¡Meta alcanzada!");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

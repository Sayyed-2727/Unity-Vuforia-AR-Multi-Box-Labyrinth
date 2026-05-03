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
        int totalCoins = 0;

        // Buscar la bola y obtener sus monedas
        GameObject bola = GameObject.FindGameObjectWithTag("Esfera");
        if (bola != null)
        {
            BolaController controller = bola.GetComponent<BolaController>();
            if (controller != null)
                totalCoins = controller.monedas;
        }

        // Mostrar texto con monedas recogidas
        if (textoVictoria != null)
        {
            textoVictoria.gameObject.SetActive(true);
            textoVictoria.text = "¡¡NIVEL COMPLETADO!!\nMonedas recogidas: " + totalCoins;
        }

        // Reproducir sonido
        if (sonidoVictoria != null && audioSource != null)
            audioSource.PlayOneShot(sonidoVictoria);

        Debug.Log("¡Meta alcanzada! Monedas recogidas: " + totalCoins);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

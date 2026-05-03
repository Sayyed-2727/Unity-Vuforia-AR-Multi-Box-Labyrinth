using UnityEngine;

public class DisappearingPlatform : MonoBehaviour
{
    [Header("Timing Settings")]
    public float visibleTime = 2f;
    public float hiddenTime = 2f;

    private Collider platformCollider;
    private Renderer platformRenderer;

    [Header("Desync Settings")]
    public float startDelay = 0f;   // Retraso inicial para desincronizar plataformas

    void Start()
    {
        platformCollider = GetComponent<Collider>();
        platformRenderer = GetComponent<Renderer>();
        StartCoroutine(PlatformRoutine());
    }

    System.Collections.IEnumerator PlatformRoutine()
    {
        // Initial delay to desync multiple platforms
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // Visible phase
            platformRenderer.enabled = true;
            platformCollider.enabled = true;
            yield return new WaitForSeconds(visibleTime);

            // Hidden phase
            platformRenderer.enabled = false;
            platformCollider.enabled = false;
            yield return new WaitForSeconds(hiddenTime);
        }
    }
}

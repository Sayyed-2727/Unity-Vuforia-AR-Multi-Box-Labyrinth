using UnityEngine;

public class Rotador : MonoBehaviour
{
    public float velocidadRotacion = 500;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Rotar verticalmente respecto al mundo (como moneda clásica)
        transform.Rotate(Vector3.up * velocidadRotacion * Time.deltaTime, Space.World);
    }
}

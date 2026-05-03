using UnityEngine;

public class BolaController : MonoBehaviour
{
    public int monedas = 0;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }


    public void enableRigidbody(bool enable)
    {
        Debug.Log("[BolaController] enableRigidbody → " + enable);

        rb.constraints = enable ? RigidbodyConstraints.None : RigidbodyConstraints.FreezeAll;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Meta")
        {
            Debug.Log("[BolaController] Meta alcanzada!\n\nHas recogido " + monedas + " monedas.");
        }
        else if(other.gameObject.name == "Coin")
        {
            other.gameObject.SetActive(false); // Desactiva la moneda al recogerla
            Debug.Log("[BolaController] Moneda recogida!");
            monedas++;
        }
    }
}

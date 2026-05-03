using UnityEngine;

public class BolaController : MonoBehaviour
{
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
            Debug.Log("[BolaController] Meta alcanzada!");
        }
    }
}

using UnityEngine;

public class EnemyAttitude : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 2f;
    public Vector3 moveDirection = Vector3.right; // Dirección inicial

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Añadir Rigidbody si no existe
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        rb.useGravity = false;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotation;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection.normalized * speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Cambiar dirección al chocar con pared
        if (collision.gameObject.CompareTag("Wall"))
        {
            moveDirection = -moveDirection;
        }
    }
}

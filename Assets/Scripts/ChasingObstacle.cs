using UnityEngine;

public class ChasingObstacle : MonoBehaviour
{
    [Header("Chasing Settings")]
    public float speed = 1.5f;
    public float activationDistance = 5f;

    private Transform target;

    void Start()
    {
        GameObject sphere = GameObject.FindGameObjectWithTag("Esfera");
        if (sphere != null)
            target = sphere.transform;
    }

    void Update()
    {
        if (target == null) return;

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance < activationDistance)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;
        }
    }
}

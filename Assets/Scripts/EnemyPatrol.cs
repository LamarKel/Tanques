using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform[] points;
    public float speed = 3f;
    public float waitAtPoint = 0.5f;

    int index = 0;
    float waitTimer = 0f;
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (points == null || points.Length == 0) return;

        Vector3 targetPos = points[index].position;
        Vector3 dir = (targetPos - transform.position);
        dir.y = 0f;

        if (dir.magnitude < 0.2f)
        {
            waitTimer += Time.fixedDeltaTime;
            if (waitTimer >= waitAtPoint)
            {
                waitTimer = 0f;
                index = (index + 1) % points.Length;
            }
            return;
        }

        Vector3 move = dir.normalized * speed * Time.fixedDeltaTime;
        Vector3 newPos = transform.position + move;

        if (rb != null)
            rb.MovePosition(newPos);
        else
            transform.position = newPos;

        // mirar hacia donde va
        if (dir.sqrMagnitude > 0.01f)
            transform.forward = dir.normalized;
    }
}

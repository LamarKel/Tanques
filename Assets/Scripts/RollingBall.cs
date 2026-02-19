using UnityEngine;

public class RollingBall : MonoBehaviour
{
    [Header("Movimiento")]
    public Vector3 direction = new Vector3(1, 0, 0); // hacia donde arranca
    public float force = 35f;

    [Header("Seguridad")]
    public float maxSpeed = 12f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Empuje constante
        rb.AddForce(direction.normalized * force, ForceMode.Force);

        // Limitar velocidad para que no se vuelva misil
        Vector3 v = rb.linearVelocity;
        Vector3 flat = new Vector3(v.x, 0, v.z);
        if (flat.magnitude > maxSpeed)
        {
            Vector3 limited = flat.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(limited.x, v.y, limited.z);
        }
    }

    void OnCollisionEnter(Collision c)
    {
        // Cambia dirección como rebote simple
        Vector3 normal = c.contacts[0].normal;
        direction = Vector3.Reflect(direction.normalized, normal);
        direction.y = 0f;

        // Extra: pequeño impulso para que no se quede pegada
        rb.AddForce(direction.normalized * 8f, ForceMode.Impulse);
    }
}

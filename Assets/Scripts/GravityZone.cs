using UnityEngine;

public class GravityZone : MonoBehaviour
{
    public float pullForce = 20f;     // fuerza de atracción
    public float rotateForce = 50f;   // fuerza de giro
    public float maxPullSpeed = 8f;

    private void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody != null
            ? other.attachedRigidbody
            : other.GetComponentInParent<Rigidbody>();

        if (rb == null) return;

        // Dirección hacia el centro
        Vector3 dir = (transform.position - rb.position);
        dir.y = 0f;

        if (dir.magnitude < 0.5f) return;

        // Atracción
        Vector3 pull = dir.normalized * pullForce;

        // Limitar velocidad para que no se vuelva loco
        if (rb.linearVelocity.magnitude < maxPullSpeed)
            rb.AddForce(pull);

        // Giro raro
        rb.AddTorque(Vector3.up * rotateForce);
    }
}

using UnityEngine;

public class BoxingGlove : MonoBehaviour
{
    [Header("Knockback settings")]
    public float pushForce = 10f;       // horizontal force
    public float upwardBoost = 3f;      // vertical push
    public float knockDuration = 0.45f; // how long player loses control

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        // If the player has a Rigidbody, push it directly
        Rigidbody rb = collision.rigidbody;
        if (rb != null)
        {
            Vector3 dir = (collision.transform.position - transform.position);
            dir.y = 0;
            if (dir.sqrMagnitude < 0.01f) dir = transform.forward;
            dir.Normalize();

            Vector3 force = dir * pushForce + Vector3.up * upwardBoost;
            rb.velocity = Vector3.zero;
            rb.AddForce(force, ForceMode.Impulse);
        }
    }
}

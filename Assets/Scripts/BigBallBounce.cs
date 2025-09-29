using UnityEngine;

public class BigBallBounce : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceForce = 15f;  // how high the player bounces
    public float pushForce = 3f;     // sideways push when landing at an angle

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                // Calculate bounce direction
                Vector3 bounceDir = Vector3.up * bounceForce;

                // Add some sideways push based on hit angle
                Vector3 horizontalPush = (collision.transform.position - transform.position).normalized * pushForce;
                horizontalPush.y = 0; // no vertical push from this part

                // Apply final bounce
                player.Bounce(bounceDir + horizontalPush);
            }
        }
    }
}

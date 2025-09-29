using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 respawnPoint; // Stores last checkpoint
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        respawnPoint = transform.position; // First spawn is default respawn
    }

    private void OnTriggerEnter(Collider other)
    {
        // If player touches checkpoint, update respawn point
        if (other.CompareTag("Checkpoint"))
        {
            respawnPoint = other.transform.position;
        }

        // If player touches spike, respawn
        if (other.CompareTag("Spike"))
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        transform.position = respawnPoint;
        rb.velocity = Vector3.zero; // Reset movement
    }
}

using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Vector3 checkpointRespawn = new Vector3(0, 50, 13.881f);

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!activated && other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                // update player's respawn point
                player.respawnPoint = checkpointRespawn;

                // change checkpoint color to bright green
                Renderer rend = GetComponent<Renderer>();
                if (rend != null)
                {
                    rend.material.color = Color.green; // bright green
                }

                activated = true; // prevents it from triggering again
            }
        }
    }
}

using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed = 2f;
    public float minX = -1.15f;
    public float maxX = -0.5f;

    private bool movingRight = true;

    void Update()
    {
        // Move right
        if (movingRight)
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
            if (transform.position.x >= maxX)
            {
                movingRight = false;
            }
        }
        // Move left
        else
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
            if (transform.position.x <= minX)
            {
                movingRight = true;
            }
        }
    }

    // When player stands on platform
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform); // Parent player to platform
        }
    }

    // When player leaves platform
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null); // Unparent player
        }
    }
}

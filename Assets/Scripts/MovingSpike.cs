using UnityEngine;

public class MovingSpike : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveDistance = 5f; // how far forward & backward it moves
    public float moveSpeed = 2f;    // how fast it moves

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position; // remember starting point
    }

    void Update()
    {
        // PingPong value goes from 0 -> moveDistance -> 0
        float offset = Mathf.PingPong(Time.time * moveSpeed, moveDistance);
        transform.position = startPos + new Vector3(0, 0, offset - (moveDistance / 2f));
    }
}

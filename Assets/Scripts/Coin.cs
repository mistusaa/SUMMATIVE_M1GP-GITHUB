using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;
    public float rotateSpeed = 100f;

    private void Update()
    {
        // spin the coin for effect
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AddCoin(value);
            }

            Destroy(gameObject); // remove coin after pickup
        }
    }
}

using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    public float mouseSensitivity = 2f;

    [Header("References")]
    public Transform playerCamera;

    [Header("Respawn Settings")]
    public Vector3 respawnPoint = new Vector3(0, 50, 0); // default spawn
    public float fallThreshold = -45f; // if y < this, respawn

    private CharacterController controller;
    private float verticalRotation = 0f;
    private Vector3 velocity;
    private bool isGrounded;

    // knockback / input lock
    private bool canMove = true;
    private Coroutine knockbackCoroutine;

    // bounce
    private float lastBounceTime = 0f;
    public float bounceCooldown = 0.2f;
    private bool isOnBigBall = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        respawnPoint = transform.position; // start location as default respawn
    }

    void Update()
    {
        if (controller.isGrounded)
        {
            // If grounded but not on a BigBall, reset sideways drift
            if (!isOnBigBall)
            {
                velocity.x = 0f;
                velocity.z = 0f;
            }
        }

        // --- Ground check ---
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // keep grounded
        }

        // --- Mouse Look ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);
        if (playerCamera != null)
            playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0, 0);

        // --- Movement ---
        if (canMove)
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");
            Vector3 move = transform.right * moveX + transform.forward * moveZ;

            // Apply horizontal input (even in air)
            controller.Move(move * moveSpeed * Time.deltaTime);

            // --- Jump ---
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }

        // --- Gravity ---
        velocity.y += gravity * Time.deltaTime;

        // Apply vertical velocity
        controller.Move(new Vector3(velocity.x, velocity.y, velocity.z) * Time.deltaTime);

        // --- Fall death ---
        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        controller.enabled = false;
        transform.position = respawnPoint;
        velocity = Vector3.zero;
        controller.enabled = true;
    }

    // Called by BoxingGlove
    public void ApplyKnockback(Vector3 force, float duration = 0.45f)
    {
        if (knockbackCoroutine != null) StopCoroutine(knockbackCoroutine);
        knockbackCoroutine = StartCoroutine(KnockbackCoroutine(force, duration));
    }

    private IEnumerator KnockbackCoroutine(Vector3 force, float duration)
    {
        canMove = false;
        velocity = force;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            yield return null;
        }
        canMove = true;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // --- Big Ball bounce ---
        BigBallBounce bigBall = hit.collider.GetComponent<BigBallBounce>();
        if (bigBall != null && Time.time > lastBounceTime + bounceCooldown)
        {
            isOnBigBall = true;

            Vector3 dir = (transform.position - bigBall.transform.position);
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = transform.forward;
            dir.Normalize();

            Vector3 bounceVel = Vector3.up * bigBall.bounceForce + dir * bigBall.pushForce;
            Bounce(bounceVel);

            lastBounceTime = Time.time;
            return;
        }
        else
        {
            isOnBigBall = false;
        }

        // --- Boxing Glove ---
        BoxingGlove glove = hit.collider.GetComponent<BoxingGlove>();
        if (glove != null)
        {
            Vector3 dir = (transform.position - glove.transform.position);
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = transform.forward;
            dir.Normalize();
            Vector3 force = dir * glove.pushForce + Vector3.up * glove.upwardBoost;
            ApplyKnockback(force, glove.knockDuration);
        }

        // --- Spike ---
        if (hit.collider.CompareTag("Spike"))
        {
            Respawn();
        }
    }

    // --- Bounce ---
    public void Bounce(Vector3 bounceVelocity)
    {
        // Replace vertical velocity
        velocity.y = bounceVelocity.y;

        // Add horizontal push only once
        velocity.x += bounceVelocity.x;
        velocity.z += bounceVelocity.z;
    }
}

using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;
    public int maxJumps = 2;

    private Rigidbody rb;
    private int jumpsLeft;
    private bool isGrounded;
    private bool wasGrounded;

    private Transform currentPlatform;
    private Vector3 lastPlatformPosition;

    private bool isFlying = false;
    private Renderer playerRenderer;
    private Color originalColor; 

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = 0;
        jumpsLeft = maxJumps;
        wasGrounded = false;
        Physics.gravity = new Vector3(0, -25f, 0);

        playerRenderer = GetComponent<Renderer>();
        originalColor = playerRenderer.material.color;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            isFlying = !isFlying;

            if (isFlying)
            {
                playerRenderer.material.color = Color.red;

                rb.useGravity = false;
                rb.linearVelocity = Vector3.zero;
            }
            else
            {
                playerRenderer.material.color = originalColor;

                rb.useGravity = true;
            }

            Debug.Log("ПОЛЕТ: " + (isFlying ? "ВКЛ" : "ВЫКЛ"));
        }

        Vector3 movement = Vector3.zero;

        if (isFlying)
        {
            if (Input.GetKey(KeyCode.W)) movement += Vector3.forward;
            if (Input.GetKey(KeyCode.S)) movement += Vector3.back;
            if (Input.GetKey(KeyCode.D)) movement += Vector3.right;
            if (Input.GetKey(KeyCode.A)) movement += Vector3.left;
            if (Input.GetKey(KeyCode.Space)) movement += Vector3.up;
            if (Input.GetKey(KeyCode.LeftShift)) movement += Vector3.down;

            rb.linearVelocity = movement.normalized * 8f;
            return;
        }

        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        if (isGrounded && !wasGrounded)
        {
            jumpsLeft = maxJumps;
        }
        wasGrounded = isGrounded;

        if (Input.GetKey(KeyCode.W)) movement += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) movement += Vector3.back;
        if (Input.GetKey(KeyCode.D)) movement += Vector3.right;
        if (Input.GetKey(KeyCode.A)) movement += Vector3.left;

        rb.MovePosition(rb.position + movement.normalized * speed * Time.fixedDeltaTime);

        if (isGrounded)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, Vector3.down, out hit, 1.1f))
            {
                if (hit.collider.CompareTag("MovingPlatform"))
                {
                    if (currentPlatform == null)
                    {
                        currentPlatform = hit.transform;
                        lastPlatformPosition = currentPlatform.position;
                    }

                    Vector3 platformDelta = currentPlatform.position - lastPlatformPosition;
                    rb.MovePosition(rb.position + platformDelta);
                    lastPlatformPosition = currentPlatform.position;
                }
                else
                {
                    currentPlatform = null;
                }
            }
        }
        else
        {
            currentPlatform = null;
        }

        if (Input.GetKeyDown(KeyCode.Space) && jumpsLeft > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            jumpsLeft--;
        }
    }
}
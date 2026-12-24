using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerExtra : MonoBehaviour
{
    public float jumpForce = 5f;
    public float dashForce = 7f;
    public Color airColor = Color.yellow;

    private Rigidbody rb;
    private Renderer rend;
    private Color normalColor;
    private Vector3 startPosition;
    private int jumpsLeft = 2;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        normalColor = rend.material.color;
        startPosition = transform.position;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        bool grounded = Physics.Raycast(transform.position, Vector3.down, 0.6f);
        if (grounded && rb.linearVelocity.y <= 0.1f) jumpsLeft = 2;
        rend.material.color = grounded ? normalColor : airColor;

        // Space: lompat, maksimal dua kali
        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsLeft > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpsLeft--;
        }

        // Shift kiri: dorongan cepat searah gerak bola
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            Vector3 direction = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).normalized;
            rb.AddForce(direction * dashForce, ForceMode.Impulse);
        }

        // Jatuh dari arena: kembali ke posisi awal
        if (transform.position.y < -5f)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = startPosition;
        }
    }
}
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerExtra : MonoBehaviour
{
    public float jumpForce = 5f;
    private Rigidbody rb;
    private Vector3 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
    }

    void Update()
    {
        // Lompat dengan Space, hanya kalau bola menyentuh lantai
        bool grounded = Physics.Raycast(transform.position, Vector3.down, 0.6f);
        if (grounded && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        // Kembali ke posisi awal kalau jatuh dari arena
        if (transform.position.y < -5f)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = startPosition;
        }
    }
}
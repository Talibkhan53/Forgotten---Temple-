using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    private Rigidbody2D rb;

    [SerializeField] private float playerSpeed = 7f;
    [SerializeField] private float jumpForce = 6f;

    private bool isGrounded  = true;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update() {
        // Horizontal Movement
        float xInput = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(xInput * playerSpeed, rb.velocity.y);

        // Jump
        if (Input.GetKeyDown(KeyCode.Space)&& isGrounded ) { 
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Ground")) {
        isGrounded = true;
        }
    }

}
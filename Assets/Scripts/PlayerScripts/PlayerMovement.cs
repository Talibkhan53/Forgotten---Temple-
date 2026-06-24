using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    private Rigidbody2D rb;
    private Animator animator;

    [SerializeField] private float playerSpeed = 7f;
    [SerializeField] private float jumpForce = 6f;

    private bool isGrounded  = true;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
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


        // Flip Code 
        if(xInput > 0.01f) {
            transform.localScale = Vector3.one;
        }
        else if (xInput < -0.01f) {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        // Animation Parameter
        animator.SetBool("run", xInput != 0);
        animator.SetBool("isGrounded", isGrounded);

    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Ground")) {
        isGrounded = true;
        }
    }




}
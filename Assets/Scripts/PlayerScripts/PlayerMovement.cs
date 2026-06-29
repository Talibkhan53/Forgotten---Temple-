using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    private Rigidbody2D rb;
    private Animator animator;
    private BoxCollider2D boxCollider;

    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    
    [SerializeField] private float playerSpeed = 7f;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float climbSpeed = 4f;


    private float xInput;
    private float yInput;

    private float laserDistance = 0.1f;
    

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update() {
        Movement();
        // Jump
        Jump();
        ClimbWall();
        

        // Flip Code 
        if(xInput > 0.01f) {
            transform.localScale = Vector3.one;
        }
        else if (xInput < -0.01f) {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        // Animation Parameter
        animator.SetBool("run", xInput != 0);
        animator.SetBool("isGrounded", IsGrounded());

        //print(IsWall());

    }


    private void Movement() {
        // Horizontal Movement
        xInput = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(xInput * playerSpeed, rb.velocity.y);

        //Vertical Input
        yInput = Input.GetAxisRaw("Vertical");
    }


    private void Jump() {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded()) {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            //isGrounded = false;
        }
    }
    private void ClimbWall() {
        if (IsWall() && !IsGrounded() && yInput > 0  ) {
            rb.velocity = new Vector2(rb.velocity.x, climbSpeed);
        }
    }

    private bool IsGrounded() {
        RaycastHit2D rayCastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, laserDistance, groundLayer);
        return rayCastHit.collider != null;
    }

    private bool IsWall() {
        RaycastHit2D rayCastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), laserDistance, wallLayer);
        return rayCastHit.collider != null;
    }

    private bool CanFire() {
        return !IsGrounded() && !IsWall() && xInput == 0;
    }

}
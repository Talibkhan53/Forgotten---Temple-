using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBallManagment : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;

    private float fireBallSpeed = 5f;
    private float direction;
    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update() {
        rb.velocity = (transform.right * fireBallSpeed);
    }

    public void SetDirection(float dir) {
        direction = dir;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        animator.SetTrigger("explode");
    }
}

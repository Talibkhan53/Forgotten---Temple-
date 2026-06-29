using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFire : MonoBehaviour
{
    private Animator animator;
    private PlayerMovement playerMovement;
    private Projectiles projectiles;
    
    //private float attackCooldown = 5f;
    private float attackCooldown = 0f;
   
    private void Awake() {
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
        projectiles = GetComponent<Projectiles>();
    }

    private void Update() {
        attackCooldown -= Time.deltaTime;
        Attack();   
    }
    void Attack() {
        if (Input.GetKeyDown(KeyCode.F) && attackCooldown <= 0) {
            animator.SetTrigger("attack");
            projectiles.Fire();
            attackCooldown = 5f;
        }
    }

}

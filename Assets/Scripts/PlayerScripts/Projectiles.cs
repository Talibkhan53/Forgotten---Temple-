using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Projectiles : MonoBehaviour
{
    private Animator animator;

    [SerializeField] GameObject fireBallPrefab;
    [SerializeField] Transform fireBallPos;
    private void Awake() {
        animator = GetComponent<Animator>();
    }
    public  void Fire() {
        GameObject fireBall = Instantiate(fireBallPrefab, fireBallPos.position, fireBallPos.rotation);
    }

}

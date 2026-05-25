using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;

    [Header("Anim")]
    [SerializeField]private Animator animator;
    [Header("Suelo")]
    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundMask
        );

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector3(
                rb.velocity.x,
                jumpForce,
                rb.velocity.z
            );
        }
    }

    void FixedUpdate()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        rb.velocity = new Vector3(
            move.x * speed,
            rb.velocity.y,
            move.z * speed
        );
        Vector3 horizontalVelocity = new Vector3(
    rb.velocity.x,
    0f,
    rb.velocity.z
);

        animator.SetFloat("Speed", horizontalVelocity.magnitude);
    }
}
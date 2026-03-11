using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;
    public int extraJumps = 1; // Number of extra jumps allowed
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    private Collider2D coll;
    

    private bool isGrounded;
    private float dirX;
    private int remainingJumps; // Track remaining jumps

    // Enumeration for player movement states
    private enum MovementState
    {
        Idle,
        Walk,
        Jumping,
        Falling
    }

    private MovementState state = MovementState.Idle;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        coll = GetComponent<Collider2D>();
         
        remainingJumps = extraJumps; // Initialize remaining jumps
    }

    void Update()
    {
        // Check if the player is grounded
        isGrounded = IsGrounded();

        // Player movement
        dirX = Input.GetAxis("Horizontal");
        Vector2 movement = new Vector2(dirX * speed, rb.velocity.y);
        rb.velocity = movement;

        // Jumping with the space bar
        if ((Input.GetButtonDown("Jump") || Input.GetKeyDown("space")) && (isGrounded || remainingJumps > 0))
        {
            Jump();
        }

        

        // Update player state based on movement and falling
        UpdateAnimationState();

        // Flip character direction
        FlipCharacter(dirX);
    }

    void Jump()
    {
        // Trigger Jumping animation
        state = MovementState.Jumping;
        anim.SetInteger("state", (int)state);

        // Apply jump force
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);

        // Decrement remaining jumps
        remainingJumps = Mathf.Max(0, remainingJumps - 1);
    }

    void UpdateAnimationState()
    {
        if (Mathf.Abs(dirX) > 0 && isGrounded)
        {
            state = MovementState.Walk;
        }
        else if (isGrounded)
        {
            // If on the ground and not walking, use the idle animation
            state = MovementState.Idle;
        }
        else if (rb.velocity.y > 0.1f)
        {
            state = MovementState.Jumping;
        }
        else if (rb.velocity.y < -0.1f)
        {
            // If falling and not on the ground, use the falling animation
            state = MovementState.Falling;
        }

        anim.SetInteger("state", (int)state);
    }

    bool IsGrounded()
    {
        float boxCastSize = 0.1f;
        RaycastHit2D hit = Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, boxCastSize, groundLayer);
        bool grounded = hit.collider != null;

        // Reset remaining jumps when grounded
        if (grounded)
        {
            remainingJumps = extraJumps;
        }

        Debug.Log("IsGrounded: " + grounded);
        return grounded;
    }

    void FlipCharacter(float horizontalInput)
    {
        if (horizontalInput < 0)
        {
            sprite.flipX = true;
        }
        else if (horizontalInput > 0)
        {
            sprite.flipX = false;
        }
    }

    public bool canAttack()
    {
        // Check if player is not moving horizontally and is on the ground
        return Mathf.Abs(dirX) == 0 && isGrounded;
    }
}
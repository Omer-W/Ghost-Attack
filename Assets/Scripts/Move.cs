using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Move : MonoBehaviour
{
    public float speed = 5f;
    public float jumpPower = 5f;
    public float dashSpeed = 12f;
    public float dashTime = 0.15f;
    public float score;
    public float health = 100;
    public ProjectileBehavior projectileBehavior;
    public ProjectileBehaviorLeft projectileBehaviorLeft;
    public Transform launchOffset;
    public Transform launchOffsetTwo;
    private Animator animator;
    private Rigidbody2D rb;
    private float horizontal;
    private bool canJump;
    private bool isDashing;
    private bool facingLeft;
    private float dashTimer;
    private float cooldown;
    private float prevDash;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        canJump = true;
        facingLeft = false;
        cooldown = 2f;
        prevDash = -Mathf.Infinity;
        score = 0;
    }

    void Update()
    {
        horizontal = 0f;
        animator.SetBool("isWalking", false);

        if (health<=0)
        {
            //Application.Quit();
            Destroy(gameObject);
        }
        if (!isDashing)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                horizontal = -1f;
                animator.SetBool("isWalking", true);
                facingLeft = true;
            }
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                horizontal = 1f;
                animator.SetBool("isWalking", true);
                facingLeft = false;
            }
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && canJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
        }

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && canDash())
        {
            prevDash = Time.time;
            StartDash();
        }
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            /*
            if (facingLeft)
            {
                Instantiate(projectileBehaviorLeft, launchOffsetTwo.position, transform.rotation);
            }
            else
            {
            */
                Instantiate(projectileBehavior, launchOffset.position, transform.rotation);
            //}
        }
    }


    void FixedUpdate()
    {
        if (isDashing)
        {
            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
            return;
        }

        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            canJump = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            canJump = false;
    }

    void StartDash()
    {
        isDashing = true;
        dashTimer = dashTime;

        float direction = horizontal != 0 ? Mathf.Sign(horizontal) : 1f;
        rb.linearVelocity = new Vector2(direction * dashSpeed, rb.linearVelocity.y);
    }
    
    bool canDash()
    {
        if (Time.time >= prevDash + cooldown)
            return true;
        return false;
    }
    
}
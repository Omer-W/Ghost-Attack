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
    public float health = 100f;
    public float mana = 100f;
    public float manaLoss = 0.1f;
    public bool facingLeft;
    public bool invisible;
    public ProjectileBehavior projectileBehavior;
    public Transform launchOffset;
    private Animator animator;
    private Rigidbody2D rb;
    private float horizontal;
    private bool canJump;
    private bool isDashing;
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
        invisible = true;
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
                if(!facingLeft)
                    flip();
                horizontal = -1f;
                animator.SetBool("isWalking", true);
            }
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                if(facingLeft)
                    flip();
                horizontal = 1f;
                animator.SetBool("isWalking", true);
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
            Instantiate(projectileBehavior, launchOffset.position, transform.rotation);
        }
        if(Keyboard.current.eKey.isPressed&&mana>0)
        {
            invisible = false;
            mana -= manaLoss;
            Debug.Log("Your Mana: " + mana);
        }
        else
        {
            invisible = true;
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

    void flip()
    {
        facingLeft = !facingLeft;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
    
}
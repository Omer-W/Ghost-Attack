using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using System.Collections;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.Universal;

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
    public float jumpsLeft = 2;
    public float enemyCount;
    public int numGhosts = 5;
    public bool facingLeft;
    public bool invisible;
    public bool ePressed;
    public ProjectileBehavior projectileBehavior;
    public RedGhost redGhost;
    public Transform launchOffset;
    public Light2D globalLight;
    public Light2D spotLight;
    private Animator animator;
    private Rigidbody2D rb;
    private float pos;
    private float horizontal;
    private bool isDashing;
    private float dashTimer;
    private float cooldown;
    private float prevDash;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        facingLeft = false;
        cooldown = 1f;
        prevDash = -Mathf.Infinity;
        score = 0;
        invisible = true;
        for (int i = 0; i < numGhosts; i++)
        {
            enemyCount++;
            pos = Random.Range(1, numGhosts);
            StartCoroutine(SpawnGhost(pos, i*2f));
        }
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
        if (enemyCount <= 0)
        {
            numGhosts *= 2;
            for (int i = 0; i < numGhosts; i++)
            {
                enemyCount++;
                pos = Random.Range(1, numGhosts);
                StartCoroutine(SpawnGhost(pos, i*2f));
            }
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

        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsLeft>0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            jumpsLeft--;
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
            ePressed = true;
            mana -= manaLoss;
            globalLight.intensity = 1;
            spotLight.intensity = 0;
        }
        else
        {
            ePressed = false;
            globalLight.intensity = 0.1f;
            spotLight.intensity = 1;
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
            jumpsLeft = 2 ;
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

    IEnumerator SpawnGhost(float pos, float delay)
    {
        yield return new WaitForSeconds(delay);
        pos = pos % 4;
        if(pos==1)
        {
            Instantiate(redGhost, new Vector3(-9, 1, 0), transform.rotation);
        }
        if(pos==2)
        {
            Instantiate(redGhost, new Vector3(7, 1, 0), transform.rotation);
        }
        if (pos==3)
        {
            Instantiate(redGhost, new Vector3(-7, 5, 0), transform.rotation);
        }
        if (pos==0)
        {
            Instantiate(redGhost, new Vector3(5, 5, 0), transform.rotation);
        }
    }
}
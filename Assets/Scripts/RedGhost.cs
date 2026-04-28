using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class RedGhost : MonoBehaviour
{
    private GameObject player;
    private float horizontal;
    private float vertical;
    private float health = 100;
    public Coin coin;
    public float speed = 1.0f;
    public float coolDownTime = 2.0f;
    public float futureTime = 0f;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(health <= 0)
        {
            player.GetComponent<Move>().score += 5;
            Instantiate(coin, gameObject.transform.position, transform.rotation);
            Debug.Log("Score: "+player.GetComponent<Move>().score);
            Destroy(gameObject);
        }
        if(gameObject.transform.position.x < player.transform.position.x)
        {
            horizontal = 1f;
        }
        else
        {
            horizontal = -1f;
        }
        if(gameObject.transform.position.y < player.transform.position.y)
        {
            vertical = 1f;
        }
        if(gameObject.transform.position.y > player.transform.position.y) 
        { 
            vertical = -1f;
        }
        if (player.GetComponent<Move>().invisible)
        {
            GetComponent<Renderer>().enabled = false;
        }
        else
        {
            GetComponent<Renderer>().enabled = true;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, vertical * speed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Projectile"))
        {
            health -= 35;
        }
        if(collision.gameObject.CompareTag("Player")&&Time.time > futureTime)
        {
            player.GetComponent<Move>().health -= 20;
            futureTime = Time.time + coolDownTime;
            Debug.Log("Your Health: "+player.GetComponent<Move>().health);
        }
    }
}

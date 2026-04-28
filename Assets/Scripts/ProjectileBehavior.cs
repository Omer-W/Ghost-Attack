using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 4.5f;
    private GameObject player;
    private bool facingLeft;
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        Physics2D.IgnoreCollision(GetComponent<Collider2D>(), player.GetComponent<Collider2D>());
        Destroy(gameObject, 5.0f);
        direction();
    }

    // Update is called once per frame
    void Update()
    {
        if (facingLeft)
        {
            transform.position += -transform.right * Time.deltaTime * speed;
        }
        else
        {
            transform.position -= -transform.right * Time.deltaTime * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("Projectile") && !collision.gameObject.CompareTag("Collectible"))
            Destroy(gameObject);
    }

    void direction()
    {
        if (player.GetComponent<Move>().facingLeft)
            facingLeft = true;
        else
            facingLeft = false;
    }

}

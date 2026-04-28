using UnityEngine;

public class HealthCoin : MonoBehaviour
{
    private GameObject player;
    public float healthIncrease;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        healthIncrease = 5;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player.GetComponent<Move>().health += healthIncrease;
            if (player.GetComponent<Move>().health > 100)
                player.GetComponent<Move>().health = 100;
            Debug.Log("Added Health! " + player.GetComponent<Move>().health);
            Destroy(gameObject);
        }
    }
}

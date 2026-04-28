using UnityEngine;

public class Coin : MonoBehaviour
{
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");   
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            player.GetComponent<Move>().mana += 5;
            Debug.Log("Added Mana! "+player.GetComponent<Move>().mana);
            Destroy(gameObject);
        }
    }
}

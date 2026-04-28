using UnityEngine;

public class Coin : MonoBehaviour
{
    private GameObject player;
    public float manaIncrease;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        manaIncrease = 5;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            player.GetComponent<Move>().mana += manaIncrease;
            if(player.GetComponent<Move>().mana > 100)
                player.GetComponent<Move>().mana = 100;
            if (player.GetComponent<Move>().mana < 0)
                player.GetComponent<Move>().mana = 0;
            Debug.Log("Added Mana! "+player.GetComponent<Move>().mana);
            Destroy(gameObject);
        }
    }
}

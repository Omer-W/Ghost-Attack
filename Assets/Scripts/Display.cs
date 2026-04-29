using UnityEngine;
using TMPro;

public class Display : MonoBehaviour
{
    public TextMeshProUGUI myText;
    private GameObject player;
    private float health;
    private float mana;
    private float score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        health = player.GetComponent<Move>().health;
        mana = player.GetComponent<Move>().mana;
        score = player.GetComponent<Move>().score;
        myText.text = "Health: " + health + "\nMana: " + mana + "\nScore: " + score;
    }
}

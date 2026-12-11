using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public List<CartaJugable> playerCarts = new List<CartaJugable>();

    public Enemy enemy;

    public Character character;

    public MesaCartas mesa;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (character.isDead)
        {
            SceneManager.LoadScene("SampleScene");
        }

        if (enemy.isDead)
        {
            SceneManager.LoadScene("VictoryScene");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Carta")
        {
            CartaJugable carta = other.gameObject.GetComponent<CartaJugable>();
            if (!playerCarts.Contains(carta))
            {
                playerCarts.Add(carta);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Carta")
        {
            CartaJugable carta = other.gameObject.GetComponent<CartaJugable>();
            if (playerCarts.Contains(carta))
            {
                playerCarts.Remove(carta);
            }
        }
    }

    public void EndTurn()
    {
        LevelController.Instance.points++;
        mesa.SetCarts();

        for (int i = playerCarts.Count - 1; i >= 0; i--)
        {
            enemy.TakeDamage(playerCarts[i].stats.damage);
            Destroy(playerCarts[i].gameObject);
        }
        playerCarts.Clear();

        if (!enemy.isDead)
        {
            enemy.Attack();
        }
        
    }
}

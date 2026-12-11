using System.Collections.Generic;
using UnityEngine;

public class MesaCartas : MonoBehaviour
{
    public List<Transform> spawnPoints;

    public List<Carta> availableCarts;

    public CartaJugable prefab;

    public List<CartaJugable> cartasCreada;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetCarts();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetCarts()
    {
        if (cartasCreada.Count > 0)
        {
            for (int i = 0; i < cartasCreada.Count; i++)
            {
                if (cartasCreada[i] != null)
                {
                    Destroy(cartasCreada[i].gameObject);
                }
            }
            cartasCreada.Clear();
        }
        
        foreach (Transform transform in spawnPoints)
        {
            CartaJugable carta = Instantiate(prefab, transform.position, transform.rotation);
            carta.stats = availableCarts[Random.Range(0, availableCarts.Count)];
            cartasCreada.Add(carta);
        }
    }
}

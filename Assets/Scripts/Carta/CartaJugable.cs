using TMPro;
using UnityEngine;

public class CartaJugable : MonoBehaviour
{
    public Carta stats;
    [SerializeField] private TextMeshProUGUI desc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        desc.text = stats.desc;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

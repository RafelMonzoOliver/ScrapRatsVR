using TMPro;
using UnityEngine;

public class CharacterLife : MonoBehaviour
{
    public Character character;
    public TextMeshProUGUI hp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        hp.text = character.actualHp + " / " + character.maxHealt;
    }
}

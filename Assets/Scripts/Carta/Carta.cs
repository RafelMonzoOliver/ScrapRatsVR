using UnityEngine;

[CreateAssetMenu(menuName = "Carta")]
public class Carta : ScriptableObject
{
    public string name;
    public string desc;

    public int damage;
    //public GameManager gameManager;

    public void Use()
    {
        Debug.Log(name);
    }
}
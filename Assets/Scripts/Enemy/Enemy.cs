using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float maxHp;
    public float hp;
    public int maxDamage;
    public int minDamage;
    public bool isDead;

    public Character target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = maxHp;
    }

    // Update is called once per frame
    void Update()
    {
        if (hp <= 0)
        {
            hp = 0;
            isDead = true;
        }
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
    }

    public void Attack()
    {
        target.TakeDamage(Random.Range(minDamage, maxDamage));
    }
    
}

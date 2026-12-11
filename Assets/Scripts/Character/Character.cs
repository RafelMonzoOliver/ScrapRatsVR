using UnityEngine;

public class Character : MonoBehaviour
{
    public int maxHealt;
    public int actualHp;

    public bool isDead;
    
    public PanelController panelController;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        actualHp = maxHealt;
    }

    // Update is called once per frame
    void Update()
    {
        if (actualHp <= 0)
        {
            actualHp = 0;
            isDead = true;
        }
    }

    public void TakeDamage(int damage)
    {
        actualHp -= damage;
        panelController.Damage();
    }
    
}

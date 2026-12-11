using UnityEngine;

public class PanelController : MonoBehaviour
{
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Damage()
    {
        animator.SetBool("Damage", true);
    }

    public void EndDamage()
    {
        animator.SetBool("Damage", false);
    }
}

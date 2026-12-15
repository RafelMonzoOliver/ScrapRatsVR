using System;
using UnityEngine;

public class Mole : MonoBehaviour
{
    public bool onFloor;
    public Transform currentPosition;

    public MoleController controller;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Floor")
        {
            onFloor = true;
        }

        if (other.tag == "Player")
        {
            onFloor = false;
        }

        if (other.tag == "Table")
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        controller.points++;
    }
}

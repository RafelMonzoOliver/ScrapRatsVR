using System;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    public static LevelController Instance;
    public int points;

    public UserDTO user;

    private void Awake()
    {
        points = 0;
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using System;
using UnityEngine;

[Serializable]
public class CounterDTO
{
    public int id;
    public string username;

    public string email;
    //public string email;
    public int points;
    
    public CounterDTO(string username, string email,int points)
    {
        this.username = username;
        this.email = email;
        this.points = points;
    }
}
using System;
using UnityEngine;

[Serializable]
public class UserDTO
{
    public string username;
    public string email;
    
    public UserDTO(string username, string email)
    {
        this.username = username;
        this.email = email;
    }

    public string getUSername()
    {
        return username;
    }
    
    public string getEmail()
    {
        return email;
    }
}
using TMPro;
using UnityEngine;

public class UserCart : MonoBehaviour
{
    public string username;
    public int userPoints;
    [SerializeField] private TextMeshProUGUI name;
    [SerializeField] private TextMeshProUGUI points;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        name.text = username;
        points.text = $"{userPoints}";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
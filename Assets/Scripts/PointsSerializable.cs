using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PointsSerializable : MonoBehaviour
{
    private const string API_URL = "https://scrapratsapi.free.beeceptor.com/api/scores";
    
    public int counter;
    private CounterDTO counterDTO;
    [SerializeField] private TextMeshProUGUI pointsText;

    [SerializeField] private VerticalLayoutGroup list;
    [SerializeField] private UserCart userCartPrefab;

    private void Awake()
    {
        counter = LevelController.Instance.points;
        counterDTO = new CounterDTO(LevelController.Instance.user.username, LevelController.Instance.user.email, counter);
            
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pointsText.text = counter.ToString();
        PostConter(counterDTO);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PostConter(CounterDTO counterDTO)
    {
        StartCoroutine(PostPlayer(API_URL, JsonUtility.ToJson(counterDTO, true)));
        
        //Destroy(LevelController.Instance.gameObject);
    }

    IEnumerator PostPlayer(string url, string json)
    {
        using (UnityWebRequest webRequest = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Dades enviades");
                //SceneManager.LoadSceneAsync("MainMenu");
                UserCart userCart = userCartPrefab;
                userCart.username = LevelController.Instance.user.username;
                userCart.userPoints = counter;
                Instantiate(userCart, list.transform);
            }
            else
            {
                Debug.LogError($"Error de xarxa " + webRequest.error);
            }
        }
    }
    
    
    public void ReturnMenu()
    {
        SceneManager.LoadScene("SampleScene");
    }
}

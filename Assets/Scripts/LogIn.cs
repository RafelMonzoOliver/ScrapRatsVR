using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class LogIn : MonoBehaviour
{
    private const string API_URL = "https://scrapratsapi.free.beeceptor.com/api/register";
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UserDTO user = new UserDTO("VRUser", "VRUser@gmail.com");
        LevelController.Instance.user = user;
        StartCoroutine(PostPlayer(API_URL, JsonUtility.ToJson(user)));
    }

    // Update is called once per frame
    void Update()
    {
        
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
                SceneManager.LoadSceneAsync("MainMenu");

            }
            else
            {
                Debug.LogError($"Error de xarxa " + webRequest.error);
            }
        }
    }

    public void GoToCombat()
    {
        SceneManager.LoadSceneAsync("CombatScene");
    }

    public void GoToMole()
    {
        SceneManager.LoadScene("Mole");
    }
}

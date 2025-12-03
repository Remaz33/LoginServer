using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class LoginResponse
{
    public string message;
    public int progress;
    public bool success;
    public string username;
}

public class AuthManager : MonoBehaviour
{
    public string serverURL = "http://127.0.0.1:5000";

    public string currentUsername;
    public int currentProgress;

   
    public void Register(string username, string email, string password)
    {
        StartCoroutine(RegisterRequest(username, email, password));
    }

    IEnumerator RegisterRequest(string username, string email, string password)
    {
        string json = $"{{\"username\":\"{username}\", \"email\":\"{email}\", \"password\":\"{password}\"}}";

        UnityWebRequest req = new UnityWebRequest(serverURL + "/register", "POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        Debug.Log("REGISTER RESPONSE = " + req.downloadHandler.text);
    }

    
    public void Login(string usernameOrEmail, string password)
    {
        StartCoroutine(LoginRequest(usernameOrEmail, password));
    }

    IEnumerator LoginRequest(string usernameOrEmail, string password)
    {
        string json = $"{{\"username\":\"{usernameOrEmail}\", \"password\":\"{password}\"}}";

        UnityWebRequest req = new UnityWebRequest(serverURL + "/login", "POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        string result = req.downloadHandler.text;
        Debug.Log("LOGIN RAW RESPONSE = " + result);

        LoginResponse data = JsonUtility.FromJson<LoginResponse>(result);

        if (data != null && data.success)
        {
            currentUsername = data.username;
            currentProgress = data.progress;

            Debug.Log(">>> Parsed Progress = " + currentProgress);
        }
        else
        {
            Debug.Log("Login FAILED.");
        }
    }

    
    public void SaveProgress(int progress)
    {
        StartCoroutine(SaveProgressRequest(progress));
    }

    IEnumerator SaveProgressRequest(int progress)
    {
        string json = $"{{\"username\":\"{currentUsername}\", \"progress\":{progress}}}";

        UnityWebRequest req = new UnityWebRequest(serverURL + "/save_progress", "POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        Debug.Log("SAVE PROGRESS RESPONSE = " + req.downloadHandler.text);
    }

    
    public void LoadProgress()
    {
        StartCoroutine(LoadProgressRequest());
    }

    IEnumerator LoadProgressRequest()
    {
        string json = $"{{\"username\":\"{currentUsername}\"}}";

        UnityWebRequest req = new UnityWebRequest(serverURL + "/load_progress", "POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        string result = req.downloadHandler.text;
        Debug.Log("LOAD PROGRESS RAW = " + result);

        LoginResponse data = JsonUtility.FromJson<LoginResponse>(result);

        if (data.success)
        {
            currentProgress = data.progress;
            Debug.Log("Loaded Progress = " + currentProgress);
        }
    }
}

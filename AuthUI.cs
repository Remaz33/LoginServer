using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class AuthUI : MonoBehaviour
{
    public AuthManager auth;

    
    public TMP_InputField regUsername;
    public TMP_InputField regEmail;
    public TMP_InputField regPassword;
    public TMP_InputField regConfirmPassword;

    
    public TMP_InputField loginUsername;
    public TMP_InputField loginPassword;

   
    public void RegisterAccount()
    {
        if (regPassword.text != regConfirmPassword.text)
        {
            Debug.Log(" Passwords do not match!");
            return;
        }

        auth.Register(regUsername.text, regEmail.text, regPassword.text);
    }

    
    public void LoginAccount()
    {
        string user = loginUsername.text;
        string pass = loginPassword.text;

        StartCoroutine(LoginFlow(user, pass));
    }

    IEnumerator LoginFlow(string user, string pass)
    {
        Debug.Log("Login button pressed.");
        auth.Login(user, pass);

        float timeout = 5f;
        float t = 0;

        while (auth.currentProgress == 0 && t < timeout)
        {
            t += Time.deltaTime;
            yield return null;
        }

        Debug.Log("LOADED PROGRESS = " + auth.currentProgress);

        if (auth.currentProgress == 0)
        {
            Debug.Log("Login failed OR progress not received.");
            yield break;
        }

        int p = auth.currentProgress;

        if (p == 1) SceneManager.LoadScene("SampleScene");
        if (p == 2) SceneManager.LoadScene("Level2");
        if (p == 3) SceneManager.LoadScene("L3");
    }

    
    public void SaveCurrentLevel(int level)
    {
        auth.SaveProgress(level);
    }
}

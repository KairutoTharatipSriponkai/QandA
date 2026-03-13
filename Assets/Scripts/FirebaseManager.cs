using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Firebase.Database;
using Firebase.Extensions;
using Google;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.UI;

[Serializable]
public class dataUsersOnline
{
    public int Uid_Online;
    public bool IsOnline;
}

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager instance;
    public string GoogleAPI = "214634128892-qrabda65884britvrqsbfrs3eo04h1mn.apps.googleusercontent.com";

    private GoogleSignInConfiguration configuration;
    private Firebase.DependencyStatus dependencyStatus = Firebase.DependencyStatus.UnavailableOther;
    Firebase.Auth.FirebaseAuth auth;
    Firebase.Auth.FirebaseUser user;

    [Header("--- Uid Online ---")]
    public dataUsersOnline dataUsersOnline;
    DatabaseReference databaseReference;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        DontDestroyOnLoad(this);
        configuration = new GoogleSignInConfiguration
        {
            WebClientId = GoogleAPI,
            RequestIdToken = true,
        };
    }
    private void OnEnable()
    {
        databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
    }
    private void Start()
    {
        InitFirebase();
    }

    void InitFirebase()
    {
        auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
    }

    public void GoogleSignInClick()
    {
        GoogleSignIn.Configuration = configuration;
        GoogleSignIn.Configuration.UseGameSignIn = false;
        GoogleSignIn.Configuration.RequestIdToken = true;
        GoogleSignIn.Configuration.RequestEmail = true;

        GoogleSignIn.DefaultInstance.SignIn().ContinueWith(OnGoogleAuthenticatedFinished);
    }

    void OnGoogleAuthenticatedFinished(Task<GoogleSignInUser> task)
    {
        if (task.IsFaulted)
        {
            Debug.LogError("Faulted");
        }
        else if (task.IsCanceled)
        {
            Debug.LogError("Cancelled");
        }
        else
        {
            Firebase.Auth.Credential credential = Firebase.Auth.GoogleAuthProvider.GetCredential(task.Result.IdToken, null);

            auth.SignInWithCredentialAsync(credential).ContinueWithOnMainThread(task => {
                if (task.IsCanceled)
                {
                    return;
                }

                if (task.IsFaulted)
                {
                    Debug.LogError("SignInWithCredentialAsync encountered an error: " + task.Exception);
                    return;
                }

                user = auth.CurrentUser;                
                GameManager.Email = user.Email;
                GameManager.Profile = user.PhotoUrl.ToString();
                string s = GameManager.Email;
                string[] pieces = s.Split('@');

                string s2 = pieces[0];
                string[] pieces2 = s2.Split('.');

                if (pieces2[0] == pieces[0]) {
                    GameManager.UsersID = pieces[0];
                   // Debug.Log("1 : " + GameManager.UsersID); 
                }
                else if (pieces2[0] != pieces[0])
                {
                    GameManager.UsersID = pieces2[0] + pieces2[1];
                   // Debug.Log("2 : " + GameManager.UsersID);
                }
                StartCoroutine(LoadDataScore());

                LoadingScenes.instance.LoadScene("RegisterScene");

              
            });
        }
    }


    public void Logout() {
        GoogleSignIn.DefaultInstance.SignOut();
        Application.Quit();
    }



    public void SaveScoreboard()
    {
        GameManager.UsersIdOnline += 1;
        dataUsersOnline.Uid_Online = GameManager.UsersIdOnline;
        if (dataUsersOnline.Uid_Online >= 2) { dataUsersOnline.IsOnline = true; }

        string json = JsonUtility.ToJson(dataUsersOnline);
        databaseReference.Child("UsersOnline").Child(GameManager.UsersID).SetRawJsonValueAsync(json);

    }

    IEnumerator LoadDataScore()
    {

        var serverData = databaseReference.Child("UsersOnline").Child(GameManager.UsersID).GetValueAsync();
        yield return new WaitUntil(predicate: () => serverData.IsCompleted);
        Debug.Log("--Complete--");

        DataSnapshot snapshot = serverData.Result;
        string jsonData = snapshot.GetRawJsonValue();

        if (jsonData != null)
        {
            Debug.Log("Server data found");
            dataUsersOnline = JsonUtility.FromJson<dataUsersOnline>(jsonData);

            GameManager.UsersIdOnline = dataUsersOnline.Uid_Online;
            if (dataUsersOnline.Uid_Online <= 0)
            {
                dataUsersOnline.Uid_Online = 0;
                dataUsersOnline.IsOnline = false;
                SaveScoreboard();
            }
            else { SaveScoreboard(); }

        }
        else
        {
            SaveScoreboard();
        }
    }

    

    private void OnApplicationQuit()
    {
        GameManager.UsersIdOnline -= 1;
        dataUsersOnline.Uid_Online = GameManager.UsersIdOnline;

        string json = JsonUtility.ToJson(dataUsersOnline);
        databaseReference.Child("UsersOnline").Child(GameManager.UsersID).SetRawJsonValueAsync(json);
    }
}
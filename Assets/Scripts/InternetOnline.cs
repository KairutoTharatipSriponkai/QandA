using Firebase.Database;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InternetOnline : MonoBehaviour
{
    [Header("Check Internet")]
    public static InternetOnline instance;
    public DataScoreboard scoreboard;
    public dataUsersOnline dataUsersOnline;
    DatabaseReference databaseReference;
    public GameObject internetPanel, UsersOnlinePanel;
    public float CooldownRecheckInternet;
    public bool Connected;

    private void Awake()
    {
        if (instance == null)
            instance = this;

    }

    void Start()
    {
        databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
        StartCoroutine(LoadDataUsersOnline());
    }

    // Update is called once per frame
    void Update()
    {
        if (CooldownRecheckInternet < 7) { CooldownRecheckInternet += Time.deltaTime; }
        else if (CooldownRecheckInternet >= 7)
        {
            StartCoroutine(checkInternetConnection((isConnected) => { }));
            StartCoroutine(LoadDataUsersOnline());
            CooldownRecheckInternet = 0;
        }
    }

    IEnumerator checkInternetConnection(Action<bool> action)
    {
        WWW www = new WWW(GameManager.Profile);
        yield return www;
        if (www.error != null)
        {
            Connected = false;
            internetPanel.SetActive(true);
        }
        else
        {
            Connected = true;
            internetPanel.SetActive(false);
        }
    }


    IEnumerator LoadDataUsersOnline()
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
            GameManager.IsOnline = dataUsersOnline.IsOnline;
            if (GameManager.IsOnline && (GameManager.UsersIdOnline>1 || scoreboard.connected))
            {
                GameManager.UsersIdOnline = 1;
                UsersOnlinePanel.SetActive(true);
                StartCoroutine(LogoutUsersOnline());
            }
            else if(GameManager.IsOnline && (GameManager.UsersIdOnline > 1 || !scoreboard.connected))
            {
                GameManager.UsersIdOnline = 1;
                UsersOnlinePanel.SetActive(true);
                StartCoroutine(LogoutUsersOnline());
            }
        }
    }

    IEnumerator LogoutUsersOnline()
    {
        yield return new WaitForSeconds(3);
        OnApplicationQuit();
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            if (!GameManager.Admin)
            {
                scoreboard.UserID = GameManager.UsersID;
                scoreboard.Name = GameManager.Name;
                scoreboard.Number = GameManager.Number;
                scoreboard.Degree = GameManager.Degree;
                scoreboard.school = GameManager.ShcoolName;
                scoreboard.mission1 = GameManager.Mission1.ToString();
                scoreboard.mission2 = GameManager.Mission2.ToString();
                scoreboard.mission3 = GameManager.Mission3.ToString();
                scoreboard.mission4 = GameManager.Mission4.ToString();
                scoreboard.mission5 = GameManager.Mission5.ToString();
                scoreboard.mission6 = GameManager.Mission6.ToString();
                scoreboard.Point = GameManager.AllMission.ToString();
                scoreboard.Profile = GameManager.Profile;
                scoreboard.connected = false;

                string json = JsonUtility.ToJson(scoreboard);
                databaseReference.Child("DataScore").Child(GameManager.indexUID.ToString()).SetRawJsonValueAsync(json);
            }
        }
        else if (focus)
        {
            if (!GameManager.Admin)
            {
                scoreboard.UserID = GameManager.UsersID;
                scoreboard.Name = GameManager.Name;
                scoreboard.Number = GameManager.Number;
                scoreboard.Degree = GameManager.Degree;

                scoreboard.school = GameManager.ShcoolName;
                scoreboard.mission1 = GameManager.Mission1.ToString();
                scoreboard.mission2 = GameManager.Mission2.ToString();
                scoreboard.mission3 = GameManager.Mission3.ToString();
                scoreboard.mission4 = GameManager.Mission4.ToString();
                scoreboard.mission5 = GameManager.Mission5.ToString();
                scoreboard.mission6 = GameManager.Mission6.ToString();

                scoreboard.Point = GameManager.AllMission.ToString();
                scoreboard.Profile = GameManager.Profile;
                scoreboard.connected = true;

                string json = JsonUtility.ToJson(scoreboard);
                databaseReference.Child("DataScore").Child(GameManager.indexUID.ToString()).SetRawJsonValueAsync(json);
            }
        }
    }

    public void OnApplicationQuit()
    {
        if (!GameManager.Admin)
        {
            scoreboard.UserID = GameManager.UsersID;
            scoreboard.Name = GameManager.Name;
            scoreboard.Number = GameManager.Number;
            scoreboard.Degree = GameManager.Degree;
            scoreboard.school = GameManager.ShcoolName;
            scoreboard.mission1 = GameManager.Mission1.ToString();
            scoreboard.mission2 = GameManager.Mission2.ToString();
            scoreboard.mission3 = GameManager.Mission3.ToString();
            scoreboard.mission4 = GameManager.Mission4.ToString();
            scoreboard.mission5 = GameManager.Mission5.ToString();
            scoreboard.mission6 = GameManager.Mission6.ToString();
            scoreboard.Point = GameManager.AllMission.ToString();
            scoreboard.Profile = GameManager.Profile;
            scoreboard.connected = false;

            string json = JsonUtility.ToJson(scoreboard);
            databaseReference.Child("DataScore").Child(GameManager.indexUID.ToString()).SetRawJsonValueAsync(json);      
        }
        FirebaseManager.instance.Logout();
    }
}

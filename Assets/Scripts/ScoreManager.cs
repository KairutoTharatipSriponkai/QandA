using Firebase.Database;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using Firebase.Auth;
using System.Reflection;
using Unity.VisualScripting;

[Serializable]
public class DataScoreboard{
    public string UserID, 
        Name,
        Number,
        Degree,
        school,
        mission1,
        mission2,
        mission3,
        mission4,
        mission5,
        mission6,
        Point,
        Profile;

    public bool connected;
}


public class ScoreManager : MonoBehaviour
{
    [Header("Data main")]
    public DataScoreboard scoreboard;
    DatabaseReference databaseReference;
    public Transform ListScore;
    public GameObject UI_Score;


    [Header("---Data Score---")]
    public dataUsersOnline dataUsersOnline;
    public List<GameObject> DataPrefeb;
    public List<int> DataScore;
    public GameObject HideData;
    public bool Check_MyID;
    public int index;

    [Header("Data Score yourself")]
    public GameObject YourselfIsAdmin;
    public Text timeRecheckScore;
    public float CooldownRecheckScore;
    public Image imageYourself;
    public string sRankID;
    public Text RankID,
        Name,
        Number,
        Degree, 
        School,
        Mission1,
        Mission2,
        Mission3,
        Mission4,
        Mission5,
        Mission6,
        Point;

    [Header("--search--")]
    public InputField[] InputFieldsSearch;
    public string NameSearch, NumberSearch, DegreeSearch, SchoolSearch; 

    private void Awake()
    {
        databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
    }
    private void OnEnable()
    {
        CooldownRecheckScore = 5;
    }
    void Start()
    {     
        LoadScoreboard();

        NameSearch = InputFieldsSearch[0].text;
        NumberSearch = InputFieldsSearch[1].text;
        DegreeSearch = InputFieldsSearch[2].text;
        SchoolSearch = InputFieldsSearch[3].text;

        if(GameManager.Admin)
            YourselfIsAdmin.SetActive(false);
    }
    private void Update()
    {
        if (CooldownRecheckScore > 0 && InternetOnline.instance.Connected) {
            CooldownRecheckScore -= Time.deltaTime;
            timeRecheckScore.text = CooldownRecheckScore.ToString("n0");
        
        }
        else if (CooldownRecheckScore <= 0 && InternetOnline.instance.Connected) { LoadScoreboard(); CooldownRecheckScore = 60; }

    }

    //=-------------- Search data -------------
    public void SearchingData() {

        NameSearch = InputFieldsSearch[0].text;
        NumberSearch = InputFieldsSearch[1].text;
        DegreeSearch = InputFieldsSearch[2].text;
        SchoolSearch = InputFieldsSearch[3].text;

        for (int i=0; i<DataPrefeb.Count; i++) {
            if (NameSearch != string.Empty && NameSearch == DataPrefeb[i].GetComponent<Scoreboard>().texts[0].text) { DataPrefeb[i].SetActive(true);  }
            else if (NumberSearch != string.Empty && NumberSearch == DataPrefeb[i].GetComponent<Scoreboard>().texts[1].text) { DataPrefeb[i].SetActive(true); }
            else if (DegreeSearch != string.Empty && DegreeSearch == DataPrefeb[i].GetComponent<Scoreboard>().texts[2].text) { DataPrefeb[i].SetActive(true); }
            else if (SchoolSearch != string.Empty && SchoolSearch == DataPrefeb[i].GetComponent<Scoreboard>().texts[11].text) { DataPrefeb[i].SetActive(true); }
            else { DataPrefeb[i].SetActive(false); }
        }
    }
    public void CloseSearch() {
        for (int i = 0; i < DataPrefeb.Count; i++)
        {
            DataPrefeb[i].SetActive(true);
        }
    }

    #region  --------------Data Scoreboard -----------------
    public void SaveScoreboard() {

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
        databaseReference.Child("DataScore").Child("Users" + index.ToString()).SetRawJsonValueAsync(json);

        StartCoroutine(LoadDataScore());
    }

 
    public void LoadScoreboard() {
        if (DataPrefeb.Count > 0)
        {
            for (int i = 0; i < DataPrefeb.Count; i++) { Destroy(DataPrefeb[i]);}
            DataPrefeb.Clear();
            DataScore.Clear();

            index = 0;
            StartCoroutine(LoadDataScore());
        }
        else
        {
            index = 0;
            StartCoroutine(LoadDataScore());
        }
    }
    IEnumerator LoadDataScore() {
        var serverData = databaseReference.Child("DataScore").Child("Users" + index.ToString()).GetValueAsync();
        yield return new WaitUntil(predicate: () => serverData.IsCompleted);
        Debug.Log("--Complete--");

        DataSnapshot snapshot = serverData.Result;
        string jsonData = snapshot.GetRawJsonValue();

        if (jsonData != null)
        {
            Debug.Log("Server data found");
            scoreboard = JsonUtility.FromJson<DataScoreboard>(jsonData);

            if (!GameManager.Admin && scoreboard.UserID == GameManager.UsersID && scoreboard.Name == GameManager.Name && scoreboard.Number == GameManager.Number && scoreboard.Degree == GameManager.Degree
                && int.Parse(scoreboard.Point) == GameManager.AllMission && scoreboard.Profile == GameManager.Profile && scoreboard.connected == true)
            {
                GameManager.indexUID = "Users" + index.ToString();
                Check_MyID = true;
                sRankID = index.ToString();
                DataPrefeb.Add(Instantiate(UI_Score, ListScore));
                DataPrefeb[index].GetComponent<Scoreboard>().NewScoreData(scoreboard.Name, scoreboard.Number, scoreboard.Degree, scoreboard.school,
                     int.Parse(scoreboard.mission1) - 1, int.Parse(scoreboard.mission2) - 1, int.Parse(scoreboard.mission3) - 1, int.Parse(scoreboard.mission4) - 1, int.Parse(scoreboard.mission5) - 1, int.Parse(scoreboard.mission6) - 1, int.Parse(scoreboard.Point) - 6,
                     index, scoreboard.Profile, scoreboard.connected);
                DataScore.Add(DataPrefeb[index].GetComponent<Scoreboard>().PointData);
                DataPrefeb[index].GetComponent<Scoreboard>().ChangeColor();

                index += 1;
                StartCoroutine(LoadDataScore());
            }
            else if (!GameManager.Admin && scoreboard.UserID == GameManager.UsersID && (scoreboard.Name != GameManager.Name || scoreboard.Number != GameManager.Number || scoreboard.Degree != GameManager.Degree
                || int.Parse(scoreboard.Point) != GameManager.AllMission || scoreboard.Profile != GameManager.Profile || scoreboard.connected != true)) {
                SaveScoreboard();
            }
            else
            {
                DataPrefeb.Add(Instantiate(UI_Score, ListScore));
                DataPrefeb[index].GetComponent<Scoreboard>().NewScoreData(scoreboard.Name, scoreboard.Number, scoreboard.Degree, scoreboard.school,
                    int.Parse(scoreboard.mission1) - 1, int.Parse(scoreboard.mission2) - 1, int.Parse(scoreboard.mission3) - 1, int.Parse(scoreboard.mission4) - 1, int.Parse(scoreboard.mission5) - 1, int.Parse(scoreboard.mission6) - 1, int.Parse(scoreboard.Point) - 6,
                    index, scoreboard.Profile, scoreboard.connected);
                DataScore.Add(DataPrefeb[index].GetComponent<Scoreboard>().PointData);

                index += 1;
                StartCoroutine(LoadDataScore());
            }
        }
        else
        {
            if (!Check_MyID && !GameManager.Admin) { SaveScoreboard(); }
            else if (Check_MyID && !GameManager.Admin)
            {
                SortInts();
                Invoke("SortList", Time.deltaTime);
            }
            else if (!Check_MyID && GameManager.Admin)
            {
                SortInts();
                Invoke("SortList", Time.deltaTime);
            }
        }

    }
    #endregion

    //=------------ Sort List ---------------
    public void SortList() {
        for (int i = 0; i < DataPrefeb.Count; i++) {
            DataPrefeb[i].transform.SetParent(HideData.transform);
        }
        StartCoroutine(SendDataCoroutine(DataScore.Count - 1));
    }

    IEnumerator SendDataCoroutine(int index)
    {
        yield return new WaitForSeconds(Time.deltaTime);
        for (int i = 0; i < DataPrefeb.Count; i++)
        {
            if (DataPrefeb[i].GetComponent<Scoreboard>().PointData == DataScore[index])
            {
                if (int.Parse(sRankID) == DataPrefeb[i].GetComponent<Scoreboard>().RankPlayer)
                {
                    dataYourself(GameManager.Profile,(DataScore.Count - index).ToString(), GameManager.Name, GameManager.Number, GameManager.Degree, GameManager.ShcoolName, 
                        GameManager.Mission1-1, GameManager.Mission2-1, GameManager.Mission3-1, GameManager.Mission4-1, GameManager.Mission5-1, GameManager.Mission6-1, GameManager.AllMission-6);
                }

                DataPrefeb[i].transform.SetParent(ListScore);
                DataPrefeb[i].GetComponent<Scoreboard>().ChangeRank(DataScore.Count - index);
                

                if (index - 1 >= 0)
                    StartCoroutine(SendDataCoroutine(index - 1));
            }
        }
    }

    public void SortInts() {
        for (int i = 0; i < DataScore.Count - 1; i++) {
            int n1 = DataScore[i];
            int n2 = DataScore[i + 1];
            if (n1 > n2) {
                int temp = DataScore[i];
                DataScore[i] = DataScore[i + 1];
                DataScore[i + 1] = temp;
                i = -1;
            }
        }
    }

    //=---------------------------Data yourself ------------
    public void dataYourself(string profile,string rank, string name, string number, string degree, string school, int mission1, int mission2, int mission3, int mission4, int mission5, int mission6, int point) {

        StartCoroutine(LoadProfilePic(profile));
        RankID.text = rank;
        Name.text = name;
        Number.text = number;
        Degree.text = degree;
        School.text = school;
        Mission1.text = mission1.ToString();
        Mission2.text = mission2.ToString();
        Mission3.text = mission3.ToString();
        Mission4.text = mission4.ToString();
        Mission5.text = mission5.ToString();
        Mission6.text = mission6.ToString();
        Point.text = point.ToString();
    }

    IEnumerator LoadProfilePic(string profile)
    {
        WWW www = new WWW(profile);
        yield return www;

        if(imageYourself.sprite != Sprite.Create(www.texture, new Rect(0, 0, www.texture.width, www.texture.height), new Vector2(0, 0)))
            imageYourself.sprite = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width, www.texture.height), new Vector2(0, 0));
    }


    private void OnApplicationFocus(bool focus)
    {
        if (!focus && GameManager.UsersIdOnline > 0)
        {
            GameManager.UsersIdOnline -= 1;
            dataUsersOnline.Uid_Online = GameManager.UsersIdOnline;

            string json = JsonUtility.ToJson(dataUsersOnline);
            databaseReference.Child("UsersOnline").Child(GameManager.UsersID).SetRawJsonValueAsync(json);

        }
        else if (focus)
        {
            GameManager.UsersIdOnline += 1;
            dataUsersOnline.Uid_Online = GameManager.UsersIdOnline;

            string json = JsonUtility.ToJson(dataUsersOnline);
            databaseReference.Child("UsersOnline").Child(GameManager.UsersID).SetRawJsonValueAsync(json);

        }
    }
}


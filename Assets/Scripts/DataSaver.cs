using Firebase.Database;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using Firebase.Auth;
using System.Reflection;

[Serializable]
public class dataAdmin
{
    public string
        Email;

}

[Serializable]
public class dataToSave
{
    public bool FirstTime;

    public string
        Email,
        Name,
        NickName,
        gender,
        Degree,
        Number,
        ShcoolName,
        Phone;

    public int
        Mission1,
        Mission2,
        Mission3,
        Mission4,
        Mission5,
        Mission6,
        AllMission;

}
public class DataSaver : MonoBehaviour
{
    public dataUsersOnline dataUsersOnline;
    public dataAdmin dataAdmin;
    public dataToSave dts;
    DatabaseReference databaseReference;
    public GameObject Register, RegisterTeacher, SignIn;
    //Firebase.Auth.FirebaseAuth auth;

    [Header("--Data Player---")]
    public GameObject ButtonsAdminUsers;
    public Image profilePic;
    public string UserID;
    public string[] DegreeList;
    public InputField Name, NickName, gender, Degree, Number, ShcoolName;
    public Text[] inputFieldTxt;
    public Text[] ErrorTxt;

    [Header("Teacher---")]
    public string TeachcerName;
    public InputField TeachName, TeachNickName, Teachgender, TeachDegree, TeachNumber, TeachShcoolName, TeachPhone;

    [Header("Loading--")]
    public GameObject Loading, LoadingFinish;

    private void Awake()
    {
        databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
        Register.SetActive(false);
        RegisterTeacher.SetActive(false);
        SignIn.SetActive(false);
    }

    private void OnEnable()
    {
        
        for (int i = 0; i < ErrorTxt.Length; i++) { ErrorTxt[i].gameObject.SetActive(false); }
        UserID = GameManager.UsersID;
    }

    [Obsolete]
    private void Start()
    {
        Loading.SetActive(true);
        LoadingFinish.SetActive(false);
        LoaddataFun(); 
    }
    public void DegreeTxt0(string Degreetext)
    {
        DegreeList[0] = Degreetext;
    }
    public void DegreeTxt1(string Degreetext)
    {
        DegreeList[1] = Degreetext;
    }
    public void DegreeTxt2(string Degreetext)
    {
        DegreeList[2] = Degreetext;
    }

    public void SavedataFun() {

        GameManager.Name = Name.text;
        GameManager.NickName = NickName.text;
        GameManager.gender = gender.text;
        Degree.text = "(" + DegreeList[0] + ")" + DegreeList[1] + "/"+DegreeList[2]; 
        GameManager.Degree = Degree.text;
        GameManager.Number = Number.text;
        GameManager.ShcoolName = ShcoolName.text;

        dts.Email = GameManager.Email;
        dts.Name = GameManager.Name;
        dts.NickName = GameManager.NickName;
        dts.gender = GameManager.gender;
        dts.Degree = GameManager.Degree;
        dts.Number = GameManager.Number;
        dts.ShcoolName = GameManager.ShcoolName;

        if (dts.FirstTime != true)
        {  
            dts.Mission1 = 1;
            dts.Mission2 = 1;
            dts.Mission3 = 1;
            dts.Mission4 = 1;
            dts.Mission5 = 1;
            dts.Mission6 = 1;
            dts.AllMission = (dts.Mission1 + dts.Mission2 + dts.Mission3 + dts.Mission4 + dts.Mission5 + dts.Mission6);

            GameManager.Mission1 = dts.Mission1;
            GameManager.Mission2 = dts.Mission2;
            GameManager.Mission3 = dts.Mission3;
            GameManager.Mission4 = dts.Mission4;
            GameManager.Mission5 = dts.Mission5;
            GameManager.Mission6 = dts.Mission6;
            GameManager.AllMission = dts.AllMission;
            dts.FirstTime = true;
        }
        

        if (string.IsNullOrEmpty(GameManager.Name) || string.IsNullOrEmpty(GameManager.NickName) || string.IsNullOrEmpty(GameManager.gender) 
            || string.IsNullOrEmpty(GameManager.Number) || string.IsNullOrEmpty(GameManager.ShcoolName))
        {
            errorText(0);
            return;
        }

        string json = JsonUtility.ToJson(dts);
        databaseReference.Child("Users").Child(UserID).SetRawJsonValueAsync(json);
        GameManager.Admin = false;
        LoadingScenes.instance.LoadScene("GameScene");
    }
    public void SavedataFunTacher()
    {

        GameManager.Name = TeachName.text;
        GameManager.NickName = TeachNickName.text;
        GameManager.gender = Teachgender.text;     
        if (TeachDegree.text == string.Empty)
        {
            GameManager.Degree = "อาจารย์ประจำรายวิชา";
        }
        else { TeachDegree.text = "(" + DegreeList[0] + ")" + DegreeList[1] + "/" + DegreeList[2]; GameManager.Degree = TeachDegree.text; }
        GameManager.Number = TeachNumber.text;
        GameManager.ShcoolName = TeachShcoolName.text;
        GameManager.Phone = TeachPhone.text;

        dts.Email = GameManager.Email;
        dts.Name = GameManager.Name;
        dts.NickName = GameManager.NickName;
        dts.gender = GameManager.gender;
        dts.Degree = GameManager.Degree;
        dts.Number = GameManager.Number;
        dts.ShcoolName = GameManager.ShcoolName;
        dts.Phone = GameManager.Phone;

        if (dts.FirstTime != true)
        {
            dts.Mission1 = 1;
            dts.Mission2 = 1;
            dts.Mission3 = 1;
            dts.Mission4 = 1;
            dts.Mission5 = 1;
            dts.Mission6 = 1;
            dts.AllMission = (dts.Mission1 + dts.Mission2 + dts.Mission3 + dts.Mission4 + dts.Mission5 + dts.Mission6);

            GameManager.Mission1 = dts.Mission1;
            GameManager.Mission2 = dts.Mission2;
            GameManager.Mission3 = dts.Mission3;
            GameManager.Mission4 = dts.Mission4;
            GameManager.Mission5 = dts.Mission5;
            GameManager.Mission6 = dts.Mission6;
            GameManager.AllMission = dts.AllMission;
            dts.FirstTime = true;
        }


        if (string.IsNullOrEmpty(GameManager.Name) || string.IsNullOrEmpty(GameManager.NickName) || string.IsNullOrEmpty(GameManager.gender)
            || string.IsNullOrEmpty(GameManager.Number) || string.IsNullOrEmpty(GameManager.ShcoolName))
        {
            errorText(0);
            return;
        }

        string json = JsonUtility.ToJson(dts);
        databaseReference.Child("Teacher").Child("Users").Child(UserID).SetRawJsonValueAsync(json);
        GameManager.Admin = true;
        LoadingScenes.instance.LoadScene("GameScene");
    }


    IEnumerator LoadDataAdmin() {
        var serverData2 = databaseReference.Child("Teacher").Child("Users").Child(UserID).GetValueAsync();
        yield return new WaitUntil(predicate: () => serverData2.IsCompleted);
        Debug.Log("--Complete--");

        DataSnapshot snapshot2 = serverData2.Result;
        string jsonData2 = snapshot2.GetRawJsonValue();

        if (jsonData2 != null)
        {
            // Debug.Log("Server data found");
            dts = JsonUtility.FromJson<dataToSave>(jsonData2);

            GameManager.Email = dts.Email;
            GameManager.Name = dts.Name;
            GameManager.NickName = dts.NickName;
            GameManager.gender = dts.gender;
            GameManager.Degree = dts.Degree;
            GameManager.Number = dts.Number;
            GameManager.ShcoolName = dts.ShcoolName;

            GameManager.Mission1 = dts.Mission1;
            GameManager.Mission2 = dts.Mission2;
            GameManager.Mission3 = dts.Mission3;
            GameManager.Mission4 = dts.Mission4;
            GameManager.Mission5 = dts.Mission5;
            GameManager.Mission6 = dts.Mission6;
            GameManager.AllMission = dts.AllMission;

            StartCoroutine(LoadProfilePic());
            inputFieldTxt[0].text = GameManager.Name;
            inputFieldTxt[1].text = GameManager.NickName;
            inputFieldTxt[2].text = GameManager.gender;
            inputFieldTxt[3].text = GameManager.Degree;
            inputFieldTxt[4].text = GameManager.Number;
            inputFieldTxt[5].text = GameManager.ShcoolName;

            SignIn.SetActive(true);
            Register.SetActive(false);
            RegisterTeacher.SetActive(false);
            for (int i = 0; i < ErrorTxt.Length; i++) { ErrorTxt[i].gameObject.SetActive(false); }
            GameManager.Admin = true;
            //StartCoroutine(CheckAdmin());
        }
        else
        {
            Register.SetActive(true);
            SignIn.SetActive(false);
            RegisterTeacher.SetActive(false);
            // Debug.Log("no data found"); 
        }
    }
    //=-----------------------------------------------------------------
    [Obsolete]
    public void LoaddataFun()
    {
        StartCoroutine(LoadDataAction());

    }

    [Obsolete]
    IEnumerator LoadDataAction() {

        var serverData = databaseReference.Child("Users").Child(UserID).GetValueAsync();
        yield return new WaitUntil(predicate: () => serverData.IsCompleted);
        Debug.Log("--Complete--");

        DataSnapshot snapshot = serverData.Result;
        string jsonData = snapshot.GetRawJsonValue();

        if (jsonData != null)
        {
           // Debug.Log("Server data found");
            dts = JsonUtility.FromJson<dataToSave>(jsonData);

            GameManager.Email = dts.Email;
            GameManager.Name = dts.Name;
            GameManager.NickName = dts.NickName;
            GameManager.gender = dts.gender;
            GameManager.Degree = dts.Degree;
            GameManager.Number = dts.Number;
            GameManager.ShcoolName = dts.ShcoolName;

            GameManager.Mission1 = dts.Mission1;
            GameManager.Mission2 = dts.Mission2;
            GameManager.Mission3 = dts.Mission3;
            GameManager.Mission4 = dts.Mission4;
            GameManager.Mission5 = dts.Mission5;
            GameManager.Mission6 = dts.Mission6;
            GameManager.AllMission = dts.AllMission;

            StartCoroutine(LoadProfilePic());
            inputFieldTxt[0].text = GameManager.Name;
            inputFieldTxt[1].text = GameManager.NickName;
            inputFieldTxt[2].text = GameManager.gender;
            inputFieldTxt[3].text = GameManager.Degree;
            inputFieldTxt[4].text = GameManager.Number;
            inputFieldTxt[5].text = GameManager.ShcoolName;

            SignIn.SetActive(true);
            Register.SetActive(false);
            RegisterTeacher.SetActive(false);
            for (int i = 0; i < ErrorTxt.Length; i++) { ErrorTxt[i].gameObject.SetActive(false); }
            GameManager.Admin = false;
        }
        else {
            StartCoroutine(LoadDataAdmin());
        }
    }


    //=----------------- Fix Data user or admin -----------
    public void FixDataUsersAdmin() {
        if (GameManager.Admin)
        {
            Register.SetActive(false);
            RegisterTeacher.SetActive(true);

        }
        else
        {
            Register.SetActive(true);
            RegisterTeacher.SetActive(false);
            ButtonsAdminUsers.SetActive(false);
        }
    }



    [Obsolete]
    IEnumerator LoadProfilePic()
    {

        WWW www = new WWW(GameManager.Profile);
        yield return www;

        profilePic.sprite = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width, www.texture.height), new Vector2(0, 0));
        Loading.SetActive(false);
        LoadingFinish.SetActive(true);
    }

    public void errorText(int index)
    {
        for (int i = 0; i < ErrorTxt.Length; i++)
        {
            if (i == index) { ErrorTxt[i].gameObject.SetActive(true); }
            else { ErrorTxt[i].gameObject.SetActive(false); }
        }
    }

    //=---------------------------- LogOut----------
    public void SignOutNow() {
        FirebaseManager.instance.Logout();
        Application.Quit();
    }


    //=---------- Playing Sound Fx ---------------------
    public void playingSoundFx(int index) {
        SoundManager.instance.PlayingSoundFx(index);
    }

    //----------------
    public void OnApplicationQuit()
    {
        FirebaseManager.instance.Logout();
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus && GameManager.UsersIdOnline > 0)
        {
            GameManager.UsersIdOnline -= 1;
            dataUsersOnline.Uid_Online = GameManager.UsersIdOnline;

            string json = JsonUtility.ToJson(dataUsersOnline);
            databaseReference.Child("UsersOnline").Child(UserID).SetRawJsonValueAsync(json);

        }
        else if (focus)
        {
            GameManager.UsersIdOnline += 1;
            dataUsersOnline.Uid_Online = GameManager.UsersIdOnline;

            string json = JsonUtility.ToJson(dataUsersOnline);
            databaseReference.Child("UsersOnline").Child(UserID).SetRawJsonValueAsync(json);

        }
    }
}

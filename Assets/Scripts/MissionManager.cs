using Firebase.Database;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using Firebase.Auth;
using System.Net;
using System.Reflection;
using UnityEngine.Networking;
using Firebase.Storage;
using Firebase.Extensions;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine.SocialPlatforms;
using UnityEngine.Tilemaps;



[Serializable]
public class dataCreateRoom
{
    public string
        NameRoom,
        Topic,
        Choice1,
        Choice2,
        Choice3,
        Choice4,
        Answers;

    public string[] UrlFile = new string[5];
    public string[] Url = new string[5];

}

[Serializable]
public class dataResult
{
    public string
        RoomID,
        Topic,
        Date, 
        Answers;

}
public class MissionManager : MonoBehaviour
{
    [Header("---Mission Current---")]
    public static MissionManager instance;
    public string ClassName;
    public int ID_Mission;
    public int MissionCur;

    [Header("---Create Room---")]
    public dataUsersOnline dataUsersOnline;
    public string User_RoomID;
    public dataToSave dts;
    public dataResult dataResult;
    public dataCreateRoom data_createRoom;
    DatabaseReference databaseReference;

    public InputField CodeRoomID;
    public InputField RoomID, Topic, Choice1, Choice2, Choice3, Choice4, Answers;
    public InputField[] Urllink;
    public GameObject[] createRoom;
    public Text[] QuestMission;
    public Text[] ErrorTxt;

    [Header("==----Url image MP3 MP4----==")]
    FirebaseStorage storage;
    StorageReference storageReference;
    public string[] UrlFile = new string[5];
    public Image[] loadImages;
    public AudioSource[] loadMP3;
    public GameObject[] loadMP4;
    public UnityEngine.Video.VideoPlayer videoPlayer;
    public GameObject VDO;

    [Header("Answer")]   
    DateTime currentTime = DateTime.Now;
    public GameObject PanelResult;
    public GameObject[] ButtonResult;
    public GameObject ButtonAnswers;
    public string AnswersResult;
    public Text[] ResultData_Users;

    [Header("--Data Member---")]
    public int index;
    public GameObject HideData;
    public bool Check_MyID;
    public DataScoreboard scoreboard;
    public List<GameObject> DataPrefeb;
    public List<int> DataScore;
    public Transform ListScore;
    public RectTransform rectTransformList;
    public GameObject UI_Score;
    public bool OnMemberRoom;
    public float CooldowmMember;
    public Text CooldownMemberTxt;


    [Header("---TEST---")]
    public bool Test_Mission;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        if (Test_Mission == true) {
            GameManager.Admin = true;
            GameManager.Email = "Oung2558@gmail.com";
            GameManager.Mission1 = 40; }

        databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
        OnMemberRoom = false;
        LoadDataMission(ID_Mission);
    }

    private void OnVideoPrepared(UnityEngine.Video.VideoPlayer video) {
        videoPlayer.Play();
    }

    private void OnEnable()
    {
        for (int i = 0; i < ErrorTxt.Length; i++) { ErrorTxt[i].gameObject.SetActive(false); }
        for (int i = 0; i < createRoom.Length; i++)
        {
            createRoom[i].SetActive(false);
        }

        if (GameManager.Admin != true)
            ButtonAnswers.SetActive(false);
    }

    void Start()
    {
        for (int i=0; i<loadImages.Length; i++) { loadImages[i].gameObject.SetActive(false); }
        for (int i = 0; i < loadMP3.Length; i++) { loadMP3[i].gameObject.SetActive(false); }
        for (int i=0; i<loadMP4.Length; i++) { loadMP4[i].gameObject.SetActive(false); }

    }

    private void Update()
    {
        if (CooldowmMember < 30 && OnMemberRoom) { CooldowmMember += Time.deltaTime; CooldownMemberTxt.text = CooldowmMember.ToString("n0"); }
        else if (CooldowmMember >= 30) { rectTransformList.sizeDelta = new Vector2(rectTransformList.sizeDelta.x, 100); LoadScoreboard(); CooldowmMember = 0; }
    }


    public void LoadDataMission(int index) {
        if (index == 1) { MissionCur = GameManager.Mission1; }
        else if (index == 2) { MissionCur = GameManager.Mission2; }
        else if (index == 3) { MissionCur = GameManager.Mission3; }
        else if (index == 4) { MissionCur = GameManager.Mission4; }
        else if (index == 5) { MissionCur = GameManager.Mission5; }
        else if (index == 6) { MissionCur = GameManager.Mission6; }
    }

    public void EventRoom(int index) {
        if (index == 0) { 
            for (int i=0; i<createRoom.Length; i++) {
                if (index == i)
                {
                    createRoom[i].SetActive(true);
                }
                else { createRoom[i].SetActive(false); }
            }
        }
        else if (index == 1)
        {
            for (int i = 0; i < createRoom.Length; i++)
            {
                if (index == i)
                {
                    createRoom[i].SetActive(true);
                }
                else { createRoom[i].SetActive(false); }
            }
        }
        else if (index == 2)
        {
            for (int i = 0; i < createRoom.Length; i++)
            {
                if (index == i)
                {
                    createRoom[i].SetActive(true);
                }
                else { createRoom[i].SetActive(false); }
            }
        }
    }


    public void CreateMissionRoom() {
        if (UploadFile.instance.Uploading) { MissionManager.instance.errorText(4); return; }


        User_RoomID = RoomID.text;

        GameManager.NameRoom =  GameManager.Name;
        GameManager.Topic = Topic.text;
        GameManager.Choice1 = Choice1.text;
        GameManager.Choice2 = Choice2.text;
        GameManager.Choice3 = Choice3.text;
        GameManager.Choice4 = Choice4.text;
        GameManager.AnswersMission = Answers.text;

        GameManager.UrlTopic = Urllink[0].text;
        GameManager.Url1 = Urllink[1].text;
        GameManager.Url2 = Urllink[2].text;
        GameManager.Url3 = Urllink[3].text;
        GameManager.Url4 = Urllink[4].text;

        data_createRoom.NameRoom = GameManager.NameRoom;
        data_createRoom.Topic = GameManager.Topic;
        data_createRoom.Choice1 = GameManager.Choice1;
        data_createRoom.Choice2 = GameManager.Choice2;
        data_createRoom.Choice3 = GameManager.Choice3;
        data_createRoom.Choice4 = GameManager.Choice4;
        data_createRoom.Answers = GameManager.AnswersMission;

        for (int i = 0; i < UrlFile.Length; i++)
        {
            data_createRoom.UrlFile[i] = UrlFile[i];
        }
        data_createRoom.Url[0] = GameManager.UrlTopic;
        data_createRoom.Url[1] = GameManager.Url1;
        data_createRoom.Url[2] = GameManager.Url2;
        data_createRoom.Url[3] = GameManager.Url3;
        data_createRoom.Url[4] = GameManager.Url4;
        

        if (string.IsNullOrEmpty(User_RoomID) || string.IsNullOrEmpty(GameManager.Topic) || string.IsNullOrEmpty(GameManager.Choice1) || string.IsNullOrEmpty(GameManager.Choice2)
           || string.IsNullOrEmpty(GameManager.Choice3) || string.IsNullOrEmpty(GameManager.Choice4) || string.IsNullOrEmpty(GameManager.AnswersMission))
        {
            errorText(0);
            return;
        }

        string json = JsonUtility.ToJson(data_createRoom);
        databaseReference.Child("ClassRoom").Child(ClassName).Child(User_RoomID).SetRawJsonValueAsync(json);

        MisionDataRoom();
        LoadScoreboard();
    }


    public void LoaddataRoom()
    {
        User_RoomID = CodeRoomID.text;
        StartCoroutine(LoadDataAction());

    }


    IEnumerator LoadDataAction()
    {
        var serverData = databaseReference.Child("ClassRoom").Child(ClassName).Child(User_RoomID).GetValueAsync();
        yield return new WaitUntil(predicate: () => serverData.IsCompleted);
        Debug.Log("--Complete--");

        DataSnapshot snapshot = serverData.Result;
        string jsonData = snapshot.GetRawJsonValue();

        if (jsonData != null && User_RoomID != string.Empty)
        {
            Debug.Log("Server data found : " + User_RoomID);
            data_createRoom = JsonUtility.FromJson<dataCreateRoom>(jsonData);

            MisionDataRoom();
            LoadScoreboard();
        }
        else
        {
            errorText(1);
            Debug.Log("no data found");
        }
    }

    //=---------------------- Mission ----------------------------------
    
    public void MisionDataRoom() {
        GameManager.NameRoom = data_createRoom.NameRoom;
        GameManager.Topic = data_createRoom.Topic;
        GameManager.Choice1 = data_createRoom.Choice1;
        GameManager.Choice2 = data_createRoom.Choice2;
        GameManager.Choice3 = data_createRoom.Choice3;
        GameManager.Choice4 = data_createRoom.Choice4;
        GameManager.AnswersMission = data_createRoom.Answers;

        for (int i = 0; i < UrlFile.Length; i++)
        {
            UrlFile[i] = data_createRoom.UrlFile[i];
        }   
        GameManager.UrlTopic = data_createRoom.Url[0];
        GameManager.Url1 = data_createRoom.Url[1];
        GameManager.Url2 = data_createRoom.Url[2];
        GameManager.Url3 = data_createRoom.Url[3];
        GameManager.Url4 = data_createRoom.Url[4];

        QuestMission[0].text = User_RoomID;
        QuestMission[1].text = GameManager.Topic;
        QuestMission[2].text = GameManager.Choice1;
        QuestMission[3].text = GameManager.Choice2;
        QuestMission[4].text = GameManager.Choice3;
        QuestMission[5].text = GameManager.Choice4;
        Load_Url();

        if (GameManager.Admin)
        {
            QuestMission[6].gameObject.SetActive(true);
            QuestMission[6].text = "Answers : " + GameManager.AnswersMission;
        }
        else { QuestMission[6].gameObject.SetActive(false); }

        
        QuestMission[7].text = GameManager.NameRoom;
        VDO.SetActive(false);
        EventRoom(2);
        StartCoroutine(LoadDataRoom());

    }

    #region ------------ Load image mp3 mp4 --------------------
    //=----------------------- Load Image -------------------
    public void UrlDataFileTopic(string url) {

        UrlFile[0] = url;
    }
    public void UrlDataFile1(string url)
    {
        UrlFile[1] = url;
    }
    public void UrlDataFile2(string url)
    {
        UrlFile[2] = url;
    }
    public void UrlDataFile3(string url)
    {
        UrlFile[3] = url;
    }
    public void UrlDataFile4(string url)
    {
        UrlFile[4] = url;
    }

   
    public void Load_Url() {
        for (int i=0; i<UrlFile.Length; i++)
        {
            if (UrlFile[i] == "Image" && UploadFile.instance.NameUrlFile[i].text != string.Empty)
            {
                if (data_createRoom.Url[i] == string.Empty)
                    return;

                loadImages[i].gameObject.SetActive(true);
                Load_Image(i);
            }
            else if (UrlFile[i] == "MP3" && UploadFile.instance.NameUrlFile[i].text != string.Empty)
            {
                if (data_createRoom.Url[i] == string.Empty)
                    return;

                loadMP3[i].gameObject.SetActive(true);
                Load_MP3(i);
            }
            else if (UrlFile[i] == "MP4" && UploadFile.instance.NameUrlFile[i].text != string.Empty)
            {
                if (data_createRoom.Url[i] == string.Empty)
                    return;

                loadMP4[i].gameObject.SetActive(true);
               // Load_MP4(i);
            }
        }
    }

    
    public void Load_Image(int index) {

        storage = FirebaseStorage.DefaultInstance;
        storageReference = storage.GetReferenceFromUrl("gs://mission-game-62b2e.appspot.com/");

        //get reference of image
        StorageReference image = storageReference.Child("Image").Child(data_createRoom.Url[index]);

        //Get the download link of file
        image.GetDownloadUrlAsync().ContinueWithOnMainThread(task =>
        {
            if (!task.IsFaulted && !task.IsCanceled)
            {
                StartCoroutine(LoadImageUrl(index, Convert.ToString(task.Result))); //Fetch file from the link
            }
            else
            {
                loadImages[index].gameObject.SetActive(false);
                Debug.Log(task.Exception);
            }
        });
    }

   
    IEnumerator LoadImageUrl(int index, string Link)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(Link);
        yield return request.SendWebRequest();

        if (request.isNetworkError || request.isHttpError)
        {
            loadImages[index].gameObject.SetActive(false);
            Debug.Log(request.error);
        }
        else
        {
            Texture2D texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

            loadImages[index].sprite = sprite;
        }
    }   
    //=-------------------------MP3 ----------------------------------------

    public void Load_MP3(int index)
    {

        storage = FirebaseStorage.DefaultInstance;
        storageReference = storage.GetReferenceFromUrl("gs://mission-game-62b2e.appspot.com/");

        //get reference of image
        StorageReference image = storageReference.Child("MP3").Child(data_createRoom.Url[index]);

        //Get the download link of file
        image.GetDownloadUrlAsync().ContinueWithOnMainThread(task =>
        {
            if (!task.IsFaulted && !task.IsCanceled)
            {
                StartCoroutine(LoadMP3Url(index, Convert.ToString(task.Result))); //Fetch file from the link
            }
            else
            {
                loadMP3[index].gameObject.SetActive(false);
                Debug.Log(task.Exception);
            }
        });
    }
    IEnumerator LoadMP3Url(int index, string Link)
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(Link, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.isNetworkError)
            {
                Debug.Log(www.error);
            }
            else
            {
              AudioClip myClip = DownloadHandlerAudioClip.GetContent(www);
                loadMP3[index].clip = myClip;
            }
        }
    }

    //=-------------------------MP4 ----------------------------------------

    public void Load_MP4(int index) {

        storage = FirebaseStorage.DefaultInstance;
        storageReference = storage.GetReferenceFromUrl("gs://mission-game-62b2e.appspot.com/");

        //get reference of image
        StorageReference image = storageReference.Child("MP4").Child(data_createRoom.Url[index]);

        //Get the download link of file
        image.GetDownloadUrlAsync().ContinueWithOnMainThread(task =>
        {
            if (!task.IsFaulted && !task.IsCanceled)
            {
                StartCoroutine(LoadMP4Url(Convert.ToString(task.Result))); //Fetch file from the link
            }
            else
            {
                errorText(5);
                Debug.Log(task.Exception);
            }
        });
    }

    IEnumerator LoadMP4Url(string Link)
    {
        videoPlayer.url = Link;
        videoPlayer.EnableAudioTrack(0, true);
        videoPlayer.Prepare();
        videoPlayer.frame = 60;
        

        yield return new WaitForSeconds(1);
        VDO.SetActive(true);
        videoPlayer.Play();
    }

 
    public void PlayingVDO(int index) {
        if (data_createRoom.Url[index] == string.Empty)
            return;

        Load_MP4(index);
    }
    public void CloseVDO() {
        videoPlayer.Stop();
        VDO.SetActive(false);
    }
    //-------------------------------------------------------
    #endregion
    public void errorText(int index)
    {
        for (int i = 0; i < ErrorTxt.Length; i++)
        {
            if (i == index) { ErrorTxt[i].gameObject.SetActive(true); Invoke("CloseErrorText", 2); }
            else { ErrorTxt[i].gameObject.SetActive(false); }
        }
    }
    public void CloseErrorText()
    {
        for (int i = 0; i < ErrorTxt.Length; i++)
        {
            ErrorTxt[i].gameObject.SetActive(false);
        }
    }

    //=--------------- Check ADMIN =----------------------------
    public void CheckAdmin() {
        if (GameManager.Admin != true) {
            errorText(2);
        }
        else if(GameManager.Admin == true)
        {
            EventRoom(1);
        }
    }

    //=--------------------- Answers -=-=-----------------
    public void ChoiceMission(string index) {
        AnswersResult = index;  
    }


    //=----------------- Data Result Room -----------------
    public void SaveResultDataMission() {

        if (AnswersResult ==  string.Empty || UploadFile.instance.Uploading)
            return;

        dataResult.RoomID = User_RoomID;
        dataResult.Topic = GameManager.Topic;
        dataResult.Answers = AnswersResult;
        dataResult.Date = currentTime.ToString();

        if (data_createRoom.Answers == dataResult.Answers)
        {
            StartCoroutine(SaveMainData());

            string json = JsonUtility.ToJson(dataResult);
            databaseReference.Child("ResultRoomData").Child(User_RoomID).Child("Correct").Child(GameManager.UsersID).SetRawJsonValueAsync(json);

            dataResultRoom();
            PanelResult.SetActive(true);

            if (!Test_Mission)
                SoundManager.instance.PlayingSoundFx(1);
        }
        else if (data_createRoom.Answers != dataResult.Answers) {
            string json = JsonUtility.ToJson(dataResult);
            databaseReference.Child("ResultRoomData").Child(User_RoomID).Child("InCorrect").Child(GameManager.UsersID).SetRawJsonValueAsync(json);

            dataResultRoom();
            PanelResult.SetActive(true);

            if (!Test_Mission)
                SoundManager.instance.PlayingSoundFx(2);
        }
        

        
    }
    IEnumerator LoadDataRoom() {
        var serverData = databaseReference.Child("ResultRoomData").Child(User_RoomID).Child("Correct").Child(GameManager.UsersID).GetValueAsync();
        yield return new WaitUntil(predicate: () => serverData.IsCompleted);
        Debug.Log("--Check Data Result--");

        DataSnapshot snapshot = serverData.Result;
        string jsonData = snapshot.GetRawJsonValue();

        if (jsonData != null && User_RoomID != string.Empty)
        {
            Debug.Log("Result data found : " + User_RoomID);
            dataResult = JsonUtility.FromJson<dataResult>(jsonData);

            dataResultRoom();
            PanelResult.SetActive(true);
        }
        else
        {
            var serverData1 = databaseReference.Child("ResultRoomData").Child(User_RoomID).Child("InCorrect").Child(GameManager.UsersID).GetValueAsync();
            yield return new WaitUntil(predicate: () => serverData1.IsCompleted);
            Debug.Log("--Check Data Result--");

            DataSnapshot snapshot1 = serverData1.Result;
            string jsonData1 = snapshot1.GetRawJsonValue();

            if (jsonData1 != null && User_RoomID != string.Empty)
            {
                Debug.Log("Result data found : " + User_RoomID);
                dataResult = JsonUtility.FromJson<dataResult>(jsonData1);

                dataResultRoom();
                PanelResult.SetActive(true);
            }
            else
            {
                for (int i = 0; i < ButtonResult.Length; i++) { ButtonResult[i].SetActive(true); }
                PanelResult.SetActive(false);
                Debug.Log("Result no data found");
            }
        }

    }

    public void dataResultRoom() {
       
        ResultData_Users[0].text = dataResult.RoomID;
        ResultData_Users[1].text = dataResult.Topic;
        ResultData_Users[2].text = dataResult.Date;
        ResultData_Users[3].text = dataResult.Answers;

        if (data_createRoom.Answers == dataResult.Answers) {
            ResultData_Users[4].gameObject.SetActive(true);
            ResultData_Users[5].gameObject.SetActive(false);
            ResultData_Users[6].text = data_createRoom.Answers;
            StartCoroutine(SoundFX(1));
                 
        }         
        else if (data_createRoom.Answers != dataResult.Answers)
        {
            ResultData_Users[4].gameObject.SetActive(false); 
            ResultData_Users[5].gameObject.SetActive(true);
            ResultData_Users[6].text = data_createRoom.Answers;
            StartCoroutine(SoundFX(2));
        }

        for (int i = 0; i < ButtonResult.Length; i++) { ButtonResult[i].SetActive(false); }
    }
    //=------------------------------------
    IEnumerator SoundFX(int index)
    {
        yield return new WaitForSeconds(1);
        SoundManager.instance.PlayingSoundFx(index);
    }
        //=------ Answer Correct ---------------
        IEnumerator SaveMainData() {
        yield return new WaitForSeconds(1);

        dts.Email = GameManager.Email;
        dts.Name = GameManager.Name;
        dts.NickName = GameManager.NickName;
        dts.gender = GameManager.gender;
        dts.Degree = GameManager.Degree;
        dts.Number = GameManager.Number;
        dts.ShcoolName = GameManager.ShcoolName;
        dts.FirstTime = true;

        if (ID_Mission == 1)
        {
            GameManager.Mission1 = GameManager.Mission1 + 1;
            dts.Mission1 = GameManager.Mission1;
            dts.Mission2 = GameManager.Mission2;
            dts.Mission3 = GameManager.Mission3;
            dts.Mission4 = GameManager.Mission4;
            dts.Mission5 = GameManager.Mission5;
            dts.Mission6 = GameManager.Mission6;
            dts.AllMission = (dts.Mission1 + dts.Mission2 + dts.Mission3 + dts.Mission4 + dts.Mission5 + dts.Mission6);
            GameManager.AllMission = dts.AllMission;
            LoadDataMission(ID_Mission);
        }
        else if (ID_Mission == 2)
        {
            dts.Mission1 = GameManager.Mission1;
            GameManager.Mission2 = GameManager.Mission2 + 1;
            dts.Mission2 = GameManager.Mission2;
            dts.Mission3 = GameManager.Mission3;
            dts.Mission4 = GameManager.Mission4;
            dts.Mission5 = GameManager.Mission5;
            dts.Mission6 = GameManager.Mission6;
            dts.AllMission = (dts.Mission1 + dts.Mission2 + dts.Mission3 + dts.Mission4 + dts.Mission5 + dts.Mission6);
            GameManager.AllMission = dts.AllMission;
            LoadDataMission(ID_Mission);
        }
        else if (ID_Mission == 3)
        {
            dts.Mission1 = GameManager.Mission1;
            dts.Mission2 = GameManager.Mission2;
            GameManager.Mission3 = GameManager.Mission3 + 1;
            dts.Mission3 = GameManager.Mission3;
            dts.Mission4 = GameManager.Mission4;
            dts.Mission5 = GameManager.Mission5;
            dts.Mission6 = GameManager.Mission6;
            dts.AllMission = (dts.Mission1 + dts.Mission2 + dts.Mission3 + dts.Mission4 + dts.Mission5 + dts.Mission6);
            GameManager.AllMission = dts.AllMission;
            LoadDataMission(ID_Mission);
        }
        else if (ID_Mission == 4)
        {
            dts.Mission1 = GameManager.Mission1;
            dts.Mission2 = GameManager.Mission2;
            dts.Mission3 = GameManager.Mission3;
            GameManager.Mission4 = GameManager.Mission4 + 1;
            dts.Mission4 = GameManager.Mission4;
            dts.Mission5 = GameManager.Mission5;
            dts.Mission6 = GameManager.Mission6;
            dts.AllMission = (dts.Mission1 + dts.Mission2 + dts.Mission3 + dts.Mission4 + dts.Mission5 + dts.Mission6);
            GameManager.AllMission = dts.AllMission;
            LoadDataMission(ID_Mission);
        }
        else if (ID_Mission == 5)
        {
            dts.Mission1 = GameManager.Mission1;
            dts.Mission2 = GameManager.Mission2;
            dts.Mission3 = GameManager.Mission3;
            dts.Mission4 = GameManager.Mission4;
            GameManager.Mission5 = GameManager.Mission5 + 1;
            dts.Mission5 = GameManager.Mission5;
            dts.Mission6 = GameManager.Mission6;
            dts.AllMission = (dts.Mission1 + dts.Mission2 + dts.Mission3 + dts.Mission4 + dts.Mission5 + dts.Mission6);
            GameManager.AllMission = dts.AllMission;
            LoadDataMission(ID_Mission);
        }
        else if (ID_Mission == 6)
        {
            dts.Mission1 = GameManager.Mission1;
            dts.Mission2 = GameManager.Mission2;
            dts.Mission3 = GameManager.Mission3;
            dts.Mission4 = GameManager.Mission4;
            dts.Mission5 = GameManager.Mission5;
            GameManager.Mission6 = GameManager.Mission6 + 1;
            dts.Mission6 = GameManager.Mission6;
            dts.AllMission = (dts.Mission1 + dts.Mission2 + dts.Mission3 + dts.Mission4 + dts.Mission5 + dts.Mission6);
            GameManager.AllMission = dts.AllMission;
            LoadDataMission(ID_Mission);
        }

        string json = JsonUtility.ToJson(dts);
        databaseReference.Child("Users").Child(GameManager.UsersID).SetRawJsonValueAsync(json);


    }

    //=---------- Playing Sound Fx ---------------------
    public void playingSoundFx(int index)
    {
        if (Test_Mission)
            return;

        SoundManager.instance.PlayingSoundFx(index);
    }

    #region ------ Data member -----------
    public void SaveScoreboard()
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
        databaseReference.Child("ResultRoomData").Child(User_RoomID).Child("Member").Child("Users" + index.ToString()).SetRawJsonValueAsync(json);

        StartCoroutine(LoadDataScore());
    }


    public void LoadScoreboard()
    {
        if (DataPrefeb.Count > 0)
        {
            for (int i = 0; i < DataPrefeb.Count; i++) { Destroy(DataPrefeb[i]); }
            DataPrefeb.Clear();
            DataScore.Clear();

            index = 0;
            StartCoroutine(LoadDataScore());
        }
        else
        {
            index = 0;
            OnMemberRoom = true;
            StartCoroutine(LoadDataScore());
        }
    }
    IEnumerator LoadDataScore()
    {
        var serverData = databaseReference.Child("ResultRoomData").Child(User_RoomID).Child("Member").Child("Users" + index.ToString()).GetValueAsync();
        yield return new WaitUntil(predicate: () => serverData.IsCompleted);
        Debug.Log("--Complete--");

        DataSnapshot snapshot = serverData.Result;
        string jsonData = snapshot.GetRawJsonValue();

        if (jsonData != null)
        {
            Debug.Log("Server data found");
            scoreboard = JsonUtility.FromJson<DataScoreboard>(jsonData);

            if (!GameManager.Admin && scoreboard.UserID == GameManager.UsersID && scoreboard.Name == GameManager.Name && scoreboard.Number == GameManager.Number && scoreboard.Degree == GameManager.Degree && scoreboard.school == GameManager.ShcoolName
                && int.Parse(scoreboard.Point) == GameManager.AllMission && scoreboard.Profile == GameManager.Profile && scoreboard.connected == true)
            {
                Check_MyID = true;
                DataPrefeb.Add(Instantiate(UI_Score, ListScore));
                DataPrefeb[index].GetComponent<Scoreboard>().NewScoreData(scoreboard.Name, scoreboard.Number, scoreboard.Degree, scoreboard.school,
                    int.Parse(scoreboard.mission1) - 1, int.Parse(scoreboard.mission2) - 1, int.Parse(scoreboard.mission3) - 1, int.Parse(scoreboard.mission4) - 1, int.Parse(scoreboard.mission5) - 1, int.Parse(scoreboard.mission6) - 1, int.Parse(scoreboard.Point)-6,
                    index, scoreboard.Profile, scoreboard.connected);
                DataScore.Add(DataPrefeb[index].GetComponent<Scoreboard>().Number);
                DataPrefeb[index].GetComponent<Scoreboard>().ChangeColor();
                rectTransformList.sizeDelta = new Vector2(rectTransformList.sizeDelta.x, rectTransformList.sizeDelta.y + 100);

                index += 1;
                StartCoroutine(LoadDataScore());
            }
            else if (!GameManager.Admin && scoreboard.UserID == GameManager.UsersID && (scoreboard.Name != GameManager.Name || scoreboard.Number != GameManager.Number || scoreboard.Degree != GameManager.Degree || scoreboard.school != GameManager.ShcoolName
                || int.Parse(scoreboard.Point) != GameManager.AllMission || scoreboard.Profile != GameManager.Profile || scoreboard.connected != true))
            {
                SaveScoreboard();
            }
            else
            {
                DataPrefeb.Add(Instantiate(UI_Score, ListScore));
                DataPrefeb[index].GetComponent<Scoreboard>().NewScoreData(scoreboard.Name, scoreboard.Number, scoreboard.Degree, scoreboard.school,
                    int.Parse(scoreboard.mission1) - 1, int.Parse(scoreboard.mission2) - 1, int.Parse(scoreboard.mission3) - 1, int.Parse(scoreboard.mission4) - 1, int.Parse(scoreboard.mission5) - 1, int.Parse(scoreboard.mission6) - 1, int.Parse(scoreboard.Point) - 6,
                    index, scoreboard.Profile, scoreboard.connected);
                DataScore.Add(DataPrefeb[index].GetComponent<Scoreboard>().Number);
                rectTransformList.sizeDelta = new Vector2(rectTransformList.sizeDelta.x, rectTransformList.sizeDelta.y + 100);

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
 

    //=------------ Sort List ---------------
    public void SortList()
    {
        for (int i = 0; i < DataPrefeb.Count; i++)
        {
            DataPrefeb[i].transform.SetParent(HideData.transform);
        }
        StartCoroutine(SendDataCoroutine(0));
    }

    IEnumerator SendDataCoroutine(int index)
    {
        yield return new WaitForSeconds(Time.deltaTime);
        for (int i = 0; i < DataPrefeb.Count; i++)
        {
            if (DataPrefeb[i].GetComponent<Scoreboard>().Number == DataScore[index])
            {
              /*  if (int.Parse(sRankID) == DataPrefeb[i].GetComponent<Scoreboard>().RankPlayer)
                {
                    dataYourself(GameManager.Profile, (DataScore.Count - index).ToString(), GameManager.Name, GameManager.Number, GameManager.Degree, GameManager.AllMission.ToString());
                }*/
                DataPrefeb[i].transform.SetParent(ListScore);

                if (index + 1 <= DataScore.Count)
                    StartCoroutine(SendDataCoroutine(index + 1));
            }
        }
    }

    public void SortInts()
    {
        for (int i = 0; i < DataScore.Count - 1; i++)
        {
            int n1 = DataScore[i];
            int n2 = DataScore[i + 1];
            if (n1 > n2)
            {
                int temp = DataScore[i];
                DataScore[i] = DataScore[i + 1];
                DataScore[i + 1] = temp;
                i = -1;
            }
        }
    }

    #endregion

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
    //-------------Out game ----------
    public void OnApplicationQuit()
    {
        FirebaseManager.instance.Logout();
    }
}

using Firebase.Database;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameScenes : MonoBehaviour
{
    [Header("--Main Game--")]
    public static GameScenes instance;
    public ScoreManager scoreManager;
    public GameObject ADMIN_ICON;
    public GameObject LoadingProfile;
    public Image profilePic;
    public Text[] DataTxt;
    public GameObject[] AllPanel;

    [Header("--Mission score--")]
    public GameObject[] Mission1_Score;
    public GameObject[] Mission2_Score;
    public GameObject[] Mission3_Score;
    public GameObject[] Mission4_Score;
    public GameObject[] Mission5_Score;
    public GameObject[] Mission6_Score;

    [Header("--search---")]
    public GameObject search;
    public GameObject[] Txtsearch;
    public bool searching;

    [Header("---TEST---")]
    public bool Test_Mission;
    private void Awake()
    {
        if (instance == null)
            instance = this;

        for (int i = 0; i < Mission1_Score.Length; i++) { Mission1_Score[i].SetActive(false); }
        for (int i = 0; i < Mission2_Score.Length; i++) { Mission2_Score[i].SetActive(false); }
        for (int i = 0; i < Mission3_Score.Length; i++) { Mission3_Score[i].SetActive(false); }
        for (int i = 0; i < Mission4_Score.Length; i++) { Mission4_Score[i].SetActive(false); }
        for (int i = 0; i < Mission5_Score.Length; i++) { Mission5_Score[i].SetActive(false); }
        for (int i = 0; i < Mission6_Score.Length; i++) { Mission6_Score[i].SetActive(false); }

        if (Test_Mission == true)
        {
            GameManager.Admin = true;
            GameManager.Email = "oung2558@gmail.com";
        }

        search.gameObject.SetActive(true);
        searching = false;
    }
    private void OnEnable()
    {
        if (GameManager.Admin == true) { ADMIN_ICON.SetActive(true); }
        else { ADMIN_ICON.SetActive(false); }

        DataScore();
    }

    [System.Obsolete]
    void Start()
    {
        for (int i = 0; i < AllPanel.Length; i++)
        {
            if (i == 0) { AllPanel[i].SetActive(true); }
            else { AllPanel[i].SetActive(false); }
        }
        LoadDataPlayer();
    }

    private void Update()
    {
        
    }

    [System.Obsolete]
    public void LoadDataPlayer() {


        StartCoroutine(LoadProfilePic());
        //Data-------------
        DataTxt[0].text = GameManager.Name;
        DataTxt[1].text = GameManager.NickName;
        DataTxt[2].text = GameManager.Number;
        DataTxt[3].text = GameManager.gender;
        DataTxt[4].text = GameManager.Degree;
        DataTxt[5].text = GameManager.ShcoolName;
    }

    [System.Obsolete]
    IEnumerator LoadProfilePic()
    {

        WWW www = new WWW(GameManager.Profile);
        yield return www;

        profilePic.sprite = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width, www.texture.height), new Vector2(0, 0));
        LoadingProfile.SetActive(false);
    }

    //=---------------------------- DATA MISSION SCORE --------------
    public void DataScore() {
        switch (GameManager.Mission1)
        {
            case 50:
                for (int i=0; i<Mission1_Score.Length;i++) { Mission1_Score[i].SetActive(true); }
                break;
            case 45:
                for (int i = 0; i < Mission1_Score.Length-1; i++) { Mission1_Score[i].SetActive(true); }
                break;
            case 40:
                for (int i = 0; i < Mission1_Score.Length-2; i++) { Mission1_Score[i].SetActive(true); }
                break;
            case 30:
                for (int i = 0; i < Mission1_Score.Length-3; i++) { Mission1_Score[i].SetActive(true); }
                break;
            case 20:
                for (int i = 0; i < Mission1_Score.Length-4; i++) { Mission1_Score[i].SetActive(true); }
                break;
            case 10:
                for (int i = 0; i < Mission1_Score.Length-5; i++) { Mission1_Score[i].SetActive(true); }
                break;
        }
        switch (GameManager.Mission2)
        {
            case 50:
                for (int i = 0; i < Mission2_Score.Length; i++) { Mission2_Score[i].SetActive(true); }
                break;
            case 45:
                for (int i = 0; i < Mission2_Score.Length - 1; i++) { Mission2_Score[i].SetActive(true); }
                break;
            case 40:
                for (int i = 0; i < Mission2_Score.Length - 2; i++) { Mission2_Score[i].SetActive(true); }
                break;
            case 30:
                for (int i = 0; i < Mission2_Score.Length - 3; i++) { Mission2_Score[i].SetActive(true); }
                break;
            case 20:
                for (int i = 0; i < Mission2_Score.Length - 4; i++) { Mission2_Score[i].SetActive(true); }
                break;
            case 10:
                for (int i = 0; i < Mission2_Score.Length - 5; i++) { Mission2_Score[i].SetActive(true); }
                break;
        }
        switch (GameManager.Mission3)
        {
            case 30:
                for (int i = 0; i < Mission3_Score.Length; i++) { Mission3_Score[i].SetActive(true); }
                break;
            case 20:
                for (int i = 0; i < Mission3_Score.Length - 1; i++) { Mission3_Score[i].SetActive(true); }
                break;
            case 10:
                for (int i = 0; i < Mission3_Score.Length - 2; i++) { Mission3_Score[i].SetActive(true); }
                break;
        }
        switch (GameManager.Mission4)
        {
            case 30:
                for (int i = 0; i < Mission4_Score.Length; i++) { Mission4_Score[i].SetActive(true); }
                break;
            case 20:
                for (int i = 0; i < Mission4_Score.Length - 1; i++) { Mission4_Score[i].SetActive(true); }
                break;
            case 10:
                for (int i = 0; i < Mission4_Score.Length - 2; i++) { Mission4_Score[i].SetActive(true); }
                break;
        }
        switch (GameManager.Mission5)
        {
            case 50:
                for (int i = 0; i < Mission5_Score.Length; i++) { Mission5_Score[i].SetActive(true); }
                break;
            case 45:
                for (int i = 0; i < Mission5_Score.Length - 1; i++) { Mission5_Score[i].SetActive(true); }
                break;
            case 40:
                for (int i = 0; i < Mission5_Score.Length - 2; i++) { Mission5_Score[i].SetActive(true); }
                break;
            case 30:
                for (int i = 0; i < Mission5_Score.Length - 3; i++) { Mission5_Score[i].SetActive(true); }
                break;
            case 20:
                for (int i = 0; i < Mission5_Score.Length - 4; i++) { Mission5_Score[i].SetActive(true); }
                break;
            case 10:
                for (int i = 0; i < Mission5_Score.Length - 5; i++) { Mission5_Score[i].SetActive(true); }
                break;
        }
        switch (GameManager.Mission6)
        {
            case 60:
                for (int i = 0; i < Mission6_Score.Length; i++) { Mission6_Score[i].SetActive(true); }
                break;
            case 50:
                for (int i = 0; i < Mission6_Score.Length - 1; i++) { Mission6_Score[i].SetActive(true); }
                break;
            case 40:
                for (int i = 0; i < Mission6_Score.Length - 2; i++) { Mission6_Score[i].SetActive(true); }
                break;
            case 30:
                for (int i = 0; i < Mission6_Score.Length - 3; i++) { Mission6_Score[i].SetActive(true); }
                break;
            case 20:
                for (int i = 0; i < Mission6_Score.Length - 4; i++) { Mission6_Score[i].SetActive(true); }
                break;
            case 10:
                for (int i = 0; i < Mission6_Score.Length - 5; i++) { Mission6_Score[i].SetActive(true); }
                break;
        }
    }

    //=----------- search---------
    public void search_data() {
        if (searching == false) {
            Txtsearch[0].gameObject.SetActive(false);
            Txtsearch[1].gameObject.SetActive(true);
            searching = true;
            scoreManager.SearchingData();
        }
       else if (searching == true)
        {
            Txtsearch[0].gameObject.SetActive(true);
            Txtsearch[1].gameObject.SetActive(false);
            searching = false;
            scoreManager.CloseSearch();
        }
    }


    //=------------------------------- Playing Sound Fx-----------------------------------
    public void playingSoundFx(int index)
    {
        SoundManager.instance.PlayingSoundFx(index);
    }

}

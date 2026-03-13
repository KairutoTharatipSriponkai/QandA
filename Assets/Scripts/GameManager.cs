using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //=------------ Data Admin -=============
    public static bool Admin;


    //=-------- Data Users -------------------------
    public static string Profile, Email, UsersID, Name, NickName, gender, Degree, Number, ShcoolName, Phone;

    public static int Mission1, Mission2, Mission3, Mission4, Mission5, Mission6, AllMission;

    //=-------------- Create Room -=================
    public static string indexUID;
    public static string NameRoom, Topic, Choice1, Choice2, Choice3, Choice4, AnswersMission;
    public static string UrlTopic, Url1, Url2, Url3, Url4;


    //=----------- Users Online ---------------
    public static int UsersIdOnline;
    public static bool IsOnline;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

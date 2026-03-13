using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using Firebase;
using Firebase.Extensions;
using Firebase.Storage;

public class LoadImage : MonoBehaviour
{
    public GameObject SetparentNew, SetparentCur;
    public static bool UpScaleNow;
    bool CheckUpScale;

    private void Start()
    {
       
    }

    public void UpScale() {
        if (!CheckUpScale && LoadImage.UpScaleNow == false) {
            this.gameObject.transform.localScale = new Vector3(2, 2, 2);
            this.gameObject.transform.SetParent(SetparentNew.transform);
           // Debug.Log(transform.localScale);
            LoadImage.UpScaleNow = true;
            CheckUpScale = true;
        }
        else if (LoadImage.UpScaleNow == true && CheckUpScale)
        {
            this.gameObject.transform.localScale = new Vector3(1, 1, 1);
            this.gameObject.transform.SetParent(SetparentCur.transform);
            //Debug.Log(transform.localScale);
            LoadImage.UpScaleNow = false;
            CheckUpScale = false;
        }

    }
}

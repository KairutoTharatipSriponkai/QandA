using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeScene : MonoBehaviour
{
    public GameObject[] CloseGameObjects;

    private void OnEnable()
    {
       
    }
    void Start()
    {
        for (int i = 0; i < CloseGameObjects.Length; i++) { CloseGameObjects[i].SetActive(false); }
    }

    public void playingFx(int index) { SoundManager.instance.PlayingSoundFx(index); }
}

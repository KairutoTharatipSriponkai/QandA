using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonGame : MonoBehaviour
{
    public int MissionID;
    public int index_Button;
    public Image imageButton;
    public Sprite[] sprites;
    public Text textNumber;
    private Animator animator;
    public Transform[] targetPlayer;
    public int MissionCur;

    private void OnEnable()
    {
       // MissionCur = MissionManager.instance.MissionCur;
    }

    void Start()
    {
        MissionCur = MissionManager.instance.MissionCur;
        animator = GetComponent<Animator>();

        if (index_Button == MissionManager.instance.MissionCur) { 
            imageButton.sprite = sprites[0];
        }
        else if (index_Button < MissionManager.instance.MissionCur) { imageButton.sprite = sprites[2]; }
        else if (index_Button > MissionManager.instance.MissionCur) { imageButton.sprite = sprites[1]; }
        LoadDataButton();
    }

    private void FixedUpdate()
    {
        if (MissionCur != MissionManager.instance.MissionCur) {
            Start();
            MissionCur = MissionManager.instance.MissionCur;
        }
    }


    public void LoadDataButton() {
        if (imageButton.sprite == sprites[0])
        {
            gameObject.GetComponent<Button>().enabled = true;
            textNumber.gameObject.SetActive(false);
            if (MissionManager.instance.MissionCur <= 30)
            {
                targetPlayer[0].gameObject.SetActive(true);
                targetPlayer[1].gameObject.SetActive(false);
                targetPlayer[0].transform.position = new Vector3(this.transform.position.x, this.transform.position.y + 0.75f, this.transform.position.z);
            }
            else if (MissionManager.instance.MissionCur > 30)
            {
                targetPlayer[0].gameObject.SetActive(false);
                targetPlayer[1].gameObject.SetActive(true);
                targetPlayer[1].transform.position = new Vector3(this.transform.position.x, this.transform.position.y + 0.75f, this.transform.position.z);
            }
        }
        else if (imageButton.sprite == sprites[2]) { 
            gameObject.GetComponent<Button>().enabled = false; textNumber.gameObject.SetActive(false); 
            //animator.enabled = false; 
        }
        else if (imageButton.sprite == sprites[1]) {
            gameObject.GetComponent<Button>().enabled = false;
            textNumber.gameObject.SetActive(false);
            //animator.enabled = false;
        }

    }
   
}

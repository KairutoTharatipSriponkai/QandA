using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Scoreboard : MonoBehaviour
{
    public Image[] BgFrame;
    public Image[] images;
    public Image[] images2;
    public Text[] texts;
    public int RankPlayer;
    public int PointData;
    public int Number;
    private void Start()
    {
        
    }
    public void NewScoreData(string name, string number, string degree, string school, int mission1, int mission2, int mission3, int mission4, int mission5, int mission6, int point, int Rank, string profile, bool connected) {
        texts[0].text = name;
        texts[1].text = number;
        Number = int.Parse(number);
        texts[2].text = degree;
        texts[3].text = point.ToString();
        PointData = point;
        texts[4].text = (Rank+1).ToString();
        RankPlayer = Rank;

        texts[5].text = mission1.ToString();
        texts[6].text = mission2.ToString();
        texts[7].text = mission3.ToString();
        texts[8].text = mission4.ToString();
        texts[9].text = mission5.ToString();
        texts[10].text = mission6.ToString();

        texts[11].text = school.ToString();

        if (connected) { BgFrame[3].color = Color.green; }
        else if (!connected){ BgFrame[3].color = Color.red; }

        StartCoroutine(LoadProfilePic(profile));
    }

    IEnumerator LoadProfilePic(string profile)
    {
        WWW www = new WWW(profile);
        yield return www;

        images2[0].sprite = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width, www.texture.height), new Vector2(0, 0));
        BgFrame[4].gameObject.SetActive(false);
    }
    //---------------------
    public void ChangeRank(int Rank) {
        texts[4].text = Rank.ToString();
        RankPlayer = Rank;
        if (RankPlayer == 1) { BgFrame[0].enabled = true; }
        else if (RankPlayer == 2) { BgFrame[1].enabled = true; }
        else if (RankPlayer == 3) { BgFrame[2].enabled = true; }

    }

    public void ChangeColor() {
        for (int i = 0; i < images.Length; i++)
        {
            images[i].color = Color.red;
        }
    }
}

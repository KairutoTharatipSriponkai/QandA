using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public AudioSource SoundMusic, SoundFx;
    public AudioClip[] MusicAudioClips;
    public AudioClip[] FxAudioClips;
    public float musicCount;
    public float fxCount;
    public Slider Music;
    public Slider Fx;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        DontDestroyOnLoad(this);
        Music = GameObject.Find("SliderMusic").GetComponent<Slider>();
        Fx = GameObject.Find("SliderFx").GetComponent<Slider>();
    }

    void Start()
    {
        Music.value = musicCount;
        Fx.value = fxCount;
        PlayingSoundMusic(0);
    }
    private void Update()
    {
        if (Music == null) { Music = GameObject.Find("SliderMusic").GetComponent<Slider>(); Music.value = musicCount; }
        else if (Music.value != musicCount) {
            musicCount = Music.value;
            SoundMusic.volume = musicCount;
        }

        if (Fx == null) { Fx = GameObject.Find("SliderFx").GetComponent<Slider>(); Fx.value = fxCount; }
        else if (Fx.value != fxCount) {
            fxCount = Fx.value;
            SoundFx.volume = fxCount;
        }
    }
    public void PlayingSoundMusic(int index) {

        SoundMusic.volume = musicCount;
        SoundMusic.clip = MusicAudioClips[index];
        SoundMusic.Play();       
    }
    public void PlayingSoundFx(int index)
    {
        SoundFx.volume = fxCount;
        SoundFx.clip = FxAudioClips[index];
        SoundFx.Play();
    }
}

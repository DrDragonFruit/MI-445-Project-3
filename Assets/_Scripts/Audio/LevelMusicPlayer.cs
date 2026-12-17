using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class LevelMusicPlayer : MonoBehaviour
{    

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private TylerTasticScore TTS;
    
    [SerializeField] private float tick = .1f;
    [SerializeField] private float minimum = -30f;
    [SerializeField] private float activeJump = -10f;

    [SerializeField] private int rank = 7;

    [SerializeField] private float masterVol = 0f;
    [SerializeField] private float sfxVol = 0f;
    [SerializeField] private float musicVol = 0f;

    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider musicSlider;

    [SerializeField] private float gVol;
    [SerializeField] private float dVol;
    [SerializeField] private float cVol;
    [SerializeField] private float bVol;
    [SerializeField] private float aVol;
    [SerializeField] private float sVol;
    [SerializeField] private float pVol;

    private const string MasterPrefKey = "MasterVolumeDB";
    private const string SFXPrefKey = "SFXVolumeDB";
    private const string MusicPrefKey = "MusicVolumeDB";

    private void Start()
    {
        masterVol = PlayerPrefs.GetFloat(MasterPrefKey, 0f);
        sfxVol = PlayerPrefs.GetFloat(SFXPrefKey, 0f);
        musicVol = PlayerPrefs.GetFloat(MusicPrefKey, 0f);

        mixer.SetFloat("masterVolume", masterVol);
        mixer.SetFloat("sfxVolume", sfxVol);
        mixer.SetFloat("musicVolume", musicVol);

        if (masterSlider != null)
        {
            masterSlider.SetValueWithoutNotify(masterVol);
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfxVol);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(musicVol);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }
    }

    void FixedUpdate()
    {

        if (TTS == null)
            return;

        rank = TTS.AccessCurrentRank();
        //rank block g
        mixer.GetFloat("volumeG", out gVol);

        if (rank == 7) {
            if (gVol < activeJump) {
                gVol = activeJump;
            }
            if (gVol < 0) {
                gVol += tick;
            }
        } else if (gVol > minimum) {
            gVol -= tick; 
        }

        mixer.SetFloat("volumeG", gVol);
        //rank block d
        mixer.GetFloat("volumeD", out dVol);

        if (rank == 6) {
            if (dVol < activeJump) {
                dVol = activeJump;
            }
            if (dVol < 0) {
                dVol += tick;
            }
        } else if (dVol > minimum) {
            dVol -= tick; 
        }

        mixer.SetFloat("volumeD", dVol);
        //rank block c
        mixer.GetFloat("volumeC", out cVol);

        if (rank == 5) {
            if (cVol < activeJump) {
                cVol = activeJump;
            }
            if (cVol < 0) {
                cVol += tick;
            }
        } else if (cVol > minimum) {
            cVol -= tick; 
        }
        
        mixer.SetFloat("volumeC", cVol);
        //rank block b
        mixer.GetFloat("volumeB", out bVol);
        if (rank == 4) {
            if (bVol < activeJump) {
                bVol = activeJump;
            }
            if (bVol < 0) {
                bVol += tick;
            }
        } else if (bVol > minimum) {
            bVol -= tick; 
        }

        mixer.SetFloat("volumeB", bVol);
        //rank block a
        mixer.GetFloat("volumeA", out aVol);

        if (rank == 3) {
            if (aVol < activeJump) {
                aVol = activeJump;
            }
            if (aVol < 0) {
                aVol += tick;
            }
        } else if (aVol > minimum) {
            aVol -= tick; 
        }

        mixer.SetFloat("volumeA", aVol);
        //rank block s
        mixer.GetFloat("volumeS", out sVol);

        if (rank == 2) {
            if (sVol < activeJump) {
                sVol = activeJump;
            }
            if (sVol < 0) {
                sVol += tick;
            }
        } else if (sVol > minimum) {
            sVol -= tick; 
        }

        mixer.SetFloat("volumeS", sVol);
        //rank block p
        mixer.GetFloat("volumeP", out pVol);

        if (rank == 1) {
            if (pVol < activeJump) {
                pVol = activeJump;
            }
            if (pVol < 0) {
                pVol += tick;
            }
        } else if (pVol > minimum) {
            pVol -= tick; 
        }

        mixer.SetFloat("volumeP", pVol);

    }

    public void SetMusicVolume(float volume)
    {
        musicVol = volume;

        mixer.SetFloat("musicVolume", musicVol);

        PlayerPrefs.SetFloat(MusicPrefKey, musicVol);
        PlayerPrefs.Save();
    }

    public void SetMasterVolume(float volume)
    {
        masterVol = volume;

        mixer.SetFloat("masterVolume", masterVol);

        PlayerPrefs.SetFloat(MasterPrefKey, masterVol);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVol = volume;

        mixer.SetFloat("sfxVolume", sfxVol);

        PlayerPrefs.SetFloat(SFXPrefKey, sfxVol);
        PlayerPrefs.Save();
    }
}
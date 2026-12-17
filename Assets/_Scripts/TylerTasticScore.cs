using UnityEngine;
using Unity.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;
using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class TylerTasticScore : MonoBehaviour
{
    [SerializeField] private Sprite Generated, Dithered, Crunched, Brushed, Artistic, Stylized, Picteresque;
    [SerializeField] private Image StyleBar, RoomPaintPercentage;
    [SerializeField] private float ParTime;
    [SerializeField] private int ParRank;
    [Range(0f, 1f)]
    [SerializeField] private float DifferenceBetweenRanks;
    public int CurrentRankNumber = 7;
    public float floatCurrentRankNumber = 7f;
    private int CurrentCurrentRankNumber;
    public float CurrentPaintPercent = 0;
    private float totalPixels;
    private float CurrentTime;
    private bool startPaintScoring = false;
    private Image StyleMeterText;
    private double elapsedTime;
    [SerializeField] private PaintTracker paintTracker;

    //bost brocessing
    [SerializeField] private Volume postProcessVolume;
    private ChromaticAberration _chromaticAberration;
    [SerializeField] private float lerpSpeed = 5f;
    void Start()
    {
        totalPixels = paintTracker.accessTotalPixels();
        StyleMeterText = GetComponent<Image>();

        if (postProcessVolume.profile.TryGet(out _chromaticAberration))
        {
            _chromaticAberration.intensity.overrideState = true;
        }
    }

    void Update()
    {
        CurrentTime += Time.deltaTime;
        if (paintTracker.accessTotalPaintedPixels() > 0 && !startPaintScoring)
        {
            startPaintScoring = true;
        }
        UpdateChromaticAberration();
        UpdateStyleBar();
        UpdateRoomPaintPercentage();
    }

    
        


    void LateUpdate()
    {
        //Current_Rank_Number = Par_Rank_Number − log(Current_Paint_Percent ÷ (Current_Time ÷ Par_Time)) ÷ log(1 + Difference_Between Ranks)
        if (startPaintScoring)
        {
            //Debug.Log(paintTracker.accessTotalPaintedPixels());
        CurrentPaintPercent = ((paintTracker.accessMapWidePaintedPixels() / paintTracker.accessTotalPixels()));
        //Debug.Log(CurrentPaintPercent);
        CurrentRankNumber = Mathf.Clamp((int)(ParRank - Mathf.Log(CurrentPaintPercent / (CurrentTime/ParTime)) / Mathf.Log(1 + DifferenceBetweenRanks)), 1, 7);
        floatCurrentRankNumber = Mathf.Clamp((ParRank - Mathf.Log(CurrentPaintPercent / (CurrentTime/ParTime)) / Mathf.Log(1 + DifferenceBetweenRanks)), 1f, 7f);
        updateStyleText();
        //Debug.Log("current rank number:" + CurrentRankNumber);
        }
    }

    void updateStyleText()
    {
        if (CurrentRankNumber == 7)
        {
            StyleMeterText.sprite = Generated;
        }
        else if (CurrentRankNumber == 6)
        {
            StyleMeterText.sprite = Dithered;
        }
        else if (CurrentRankNumber == 5)
        {
            StyleMeterText.sprite = Crunched;
        }
        else if (CurrentRankNumber == 4)
        {
            StyleMeterText.sprite = Brushed;
        }
        else if (CurrentRankNumber == 3)
        {
            StyleMeterText.sprite = Artistic;
        }
        else if (CurrentRankNumber == 2)
        {
            StyleMeterText.sprite = Stylized;
        }
        else if (CurrentRankNumber == 1)
        {
            StyleMeterText.sprite = Picteresque;
        }
    }

    private void UpdateChromaticAberration()
    {
        if (_chromaticAberration == null) return;

        float t = Mathf.InverseLerp(7f, 1f, CurrentRankNumber);
        float targetIntensity = Mathf.Lerp(0, .25f, t);
        _chromaticAberration.intensity.value = Mathf.Lerp(_chromaticAberration.intensity.value, targetIntensity, Time.deltaTime * lerpSpeed);
    }

    private void UpdateStyleBar()
    {
        

        StyleBar.fillAmount = (7 - floatCurrentRankNumber)/7;
    }

    private void UpdateRoomPaintPercentage()
    {
        RoomPaintPercentage.fillAmount = paintTracker.accessTotalPaintedPixels() / (paintTracker.accessCanvasPixels());
    }

    public float accessCurrentScore()
    {
        return floatCurrentRankNumber;
    }

    public Sprite GetStyleSprite()
    {
        return StyleMeterText.sprite;
    }
}

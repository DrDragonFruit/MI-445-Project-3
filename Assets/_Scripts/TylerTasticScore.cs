using UnityEngine;
using Unity.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;
using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem;
using System.Drawing;


public class TylerTasticScore : MonoBehaviour
{
    [SerializeField] private Sprite Generated, Dithered, Crunched, Brushed, Artistic, Stylized, Picteresque;
    [SerializeField] private Image StyleBar, RoomPaintPercentage, faceplate;
    [SerializeField] private GameObject RoomclearGO, RoomclearArrow;
    [SerializeField] private Sprite faceplateGenerated, faceplateDithered, faceplateCrunched, faceplateBrushed, faceplateArtistic, faceplateStylized, faceplatePicteresque;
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
    [SerializeField] private Texture2D defaultCursor, grappleableCursor;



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
        UpdateCursor();
        UpdateChromaticAberration();
        UpdateStyleBar();
        UpdateRoomPaintPercentage();
    }

    public Sprite GetStyleSprite()
    {
        return StyleMeterText.sprite;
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
            faceplate.sprite = faceplateGenerated;
        }
        else if (CurrentRankNumber == 6)
        {
            StyleMeterText.sprite = Dithered;
            faceplate.sprite = faceplateDithered;
        }
        else if (CurrentRankNumber == 5)
        {
            StyleMeterText.sprite = Crunched;
            faceplate.sprite = faceplateCrunched;
        }
        else if (CurrentRankNumber == 4)
        {
            StyleMeterText.sprite = Brushed;
            faceplate.sprite = faceplateBrushed;
        }
        else if (CurrentRankNumber == 3)
        {
            StyleMeterText.sprite = Artistic;
            faceplate.sprite = faceplateArtistic;
        }
        else if (CurrentRankNumber == 2)
        {
            StyleMeterText.sprite = Stylized;
            faceplate.sprite = faceplateStylized;
        }
        else if (CurrentRankNumber == 1)
        {
            StyleMeterText.sprite = Picteresque;
            faceplate.sprite = faceplatePicteresque;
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
        
        if (paintTracker.accessTotalPaintedPixels() / (paintTracker.accessCanvasPixels()) == 0f)
        {
            RoomclearGO.SetActive(true);
            RoomclearArrow.SetActive(true);
        }
        else
        {
            RoomclearGO.SetActive(false);
            RoomclearArrow.SetActive(false);
        }
    }

    private void UpdateCursor()
    {
        /*if (Mouse.current == null)
        {
            return;
        }*/
        Vector3 mousepos = Mouse.current.position.ReadValue();
        mousepos.z = 10f;
        Vector3 worldpos = Camera.main.ScreenToWorldPoint(mousepos);




        if (Physics.Raycast(worldpos, Vector3.down, 5f, 3) || Physics.Raycast(worldpos, Vector3.down, 5f, 6))
        {
            Debug.Log("Yo I hit something");
            Cursor.SetCursor(grappleableCursor, Vector2.zero, CursorMode.Auto);
        }
        else
        {
            Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);
        }


    }

    public float accessCurrentScore()
    {
        return floatCurrentRankNumber;
    }

    public int AccessCurrentRank()
    {
        return CurrentRankNumber;
    }
}

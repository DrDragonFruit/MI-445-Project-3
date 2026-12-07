using UnityEngine;
using Unity.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;
using System;


public class TylerTasticScore : MonoBehaviour
{
    [SerializeField] private Sprite Generated, Dithered, Crunched, Brushed, Artistic, Stylized, Picteresque;
    [SerializeField] private float ParTime;
    [SerializeField] private int ParRank;
    [Range(0f, 1f)]
    [SerializeField] private float DifferenceBetweenRanks;
    public int CurrentRankNumber;
    private int CurrentCurrentRankNumber;
    public float CurrentPaintPercent = 0;
    private float totalPixels;
    private float CurrentTime;
    private bool startPaintScoring = false;
    private Image StyleMeterText;
    private double elapsedTime;
    [SerializeField] private PaintTracker paintTracker;
    void Start()
    {
        totalPixels = paintTracker.accessTotalPixels();
        StyleMeterText = GetComponent<Image>();
    }

    void Update()
    {
        CurrentTime += Time.deltaTime;
        if (paintTracker.accessTotalPaintedPixels() > 0 && !startPaintScoring)
        {
            startPaintScoring = true;
        }
    }

    
        


    void LateUpdate()
    {
        if (startPaintScoring)
        {
            //Debug.Log(paintTracker.accessTotalPaintedPixels());
        CurrentPaintPercent = ((paintTracker.accessMapWidePaintedPixels() / paintTracker.accessTotalPixels()) * 100f);
        //Debug.Log(CurrentPaintPercent);
        CurrentRankNumber = (int)(ParRank - Mathf.Log(CurrentPaintPercent / (CurrentTime/ParTime)) / Mathf.Log(1 + DifferenceBetweenRanks));
        updateStyleText();
        //Debug.Log(CurrentRankNumber);
        }
    }

    void updateStyleText()
    {
        if (CurrentRankNumber >= 7)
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
        else if (CurrentRankNumber <= 1)
        {
            StyleMeterText.sprite = Picteresque;
        }
    }
}

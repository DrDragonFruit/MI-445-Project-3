using UnityEngine;
using Unity.Collections;
using System.Collections.Generic;

public class PaintTracker : MonoBehaviour
{
    [SerializeField] private Color maskColor;
    [SerializeField] private List<GameObject> paintCanvasses = new List<GameObject>();
    [Range(0f, 1f)]
    public float tolerance = 0.1f;
    private Texture2D readbackTexture;
    private float totalPixels;
    private float totalPaintedPixels;
    private float mapWidePaintedPixels;
    private float previousPaintedPixels;
    private bool hasRun;
    private PaintManager paintManager;
    [SerializeField] private GameObject currentCanvas;
    private int c;

    void Start()
    {
        if (paintCanvasses != null)
        {
            currentCanvas = paintCanvasses[0];
            for (int i = 0; i < paintCanvasses.Count; i++)
            {
                totalPixels += paintCanvasses[i].GetComponent<PaintManager>().returnPixelCount();
            }
        }
    }

    public float accessTotalPixels()
    {
        return totalPixels;
    }

    public float accessTotalPaintedPixels()
    {
        return totalPaintedPixels;
    }

    public float accessCanvasPixels()
    {
        return currentCanvas.GetComponent<PaintManager>().returnPixelCount();
    }

    public float accessCanvasPaintPercentage()
    {
        return currentCanvas.GetComponent<PaintManager>().accessPaintPercentage();
    }

    public float accessMapWidePaintedPixels()
    {
        return mapWidePaintedPixels;
    }

    public GameObject accessCurrentCanvas()
    {
        return currentCanvas;
    }

    public void updateCanvas()
    {
        c += 1;
        if (c < paintCanvasses.Count)
        {
                currentCanvas = paintCanvasses[c];
        }
        else
        {
            currentCanvas = paintCanvasses[(c-1)];
        }
    }

    public void resetTotalPainted()
    {
        totalPaintedPixels = 0;
        previousPaintedPixels = 0f;
    }


    public float CountGreenPixels(RenderTexture rt)
    {
        if (rt == null) return 0;

        if (readbackTexture == null || readbackTexture.width != rt.width || readbackTexture.height != rt.height)
        {
            if (readbackTexture != null) Destroy(readbackTexture);
            bool isLinear = QualitySettings.activeColorSpace == ColorSpace.Linear;
            readbackTexture = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false, isLinear);
        }

        RenderTexture previousActive = RenderTexture.active;
        RenderTexture.active = rt;
        readbackTexture.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0, false);
        readbackTexture.Apply(false);
        RenderTexture.active = previousActive;

        NativeArray<Color32> pixels = readbackTexture.GetRawTextureData<Color32>();
        Color target = (QualitySettings.activeColorSpace == ColorSpace.Linear)
        ? maskColor.linear : maskColor;

        Vector3 targetVec = new Vector3(target.r, target.g, target.b);
        float sqrTolerance = tolerance * tolerance;
        int matchCount = 0;

        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 p = pixels[i];
            if (p.a < 128) continue;

            float dr = (p.r / 255f) - targetVec.x;
            float dg = (p.g / 255f) - targetVec.y;
            float db = (p.b / 255f) - targetVec.z;

            if ((dr * dr + dg * dg + db * db) <= sqrTolerance)
            {
                matchCount++;
            }
        } 
        if (currentCanvas.GetComponent<PaintManager>().returnRoomCleared() == false)
        {
            hasRun = false;
        }
        else if (currentCanvas.GetComponent<PaintManager>().returnRoomCleared() && !hasRun)
        {
            updateCanvas();
            hasRun = true;
        }

        totalPaintedPixels = matchCount;
        float delta = totalPaintedPixels - previousPaintedPixels;
        if (delta > 0f)
        {
            mapWidePaintedPixels += delta;
        }
        previousPaintedPixels = totalPaintedPixels;
        //Debug.Log($"Map Wide Painted Pixels: {mapWidePaintedPixels}");

        float percentage = (matchCount / (float)pixels.Length) * 100f;
        return percentage;
    }
}

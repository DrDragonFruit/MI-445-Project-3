using UnityEngine;
using Unity.Collections;

public class PaintTracker : MonoBehaviour
{
    [SerializeField] private Color maskColor;
    [Range(0f, 1f)]
    public float tolerance = 0.1f;
    private Texture2D readbackTexture;


    public int CountGreenPixels(RenderTexture rt)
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
        float percentage = (matchCount / (float)pixels.Length) * 100f;
        Debug.Log($"Green Pixels: {matchCount} / {pixels.Length} ({percentage:F1}%)");
        return matchCount;
    }

    /*public void CountFromThisQuad()
    {
        MeshRenderer mr = GetComponent<MeshRenderer>();
        RenderTexture rt = mr.material.GetTexture("_RenderTexture") as RenderTexture;

        if (rt != null)
        {
            int count = CountGreenPixels(rt);
            Debug.Log($"Found {count} green pixels on {gameObject.name}");
        }
        else
        {
            Debug.LogWarning("No RenderTexture found on _RenderTex!");
        }
    }
    */
}

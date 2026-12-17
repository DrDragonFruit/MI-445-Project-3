using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class BrightnessController : MonoBehaviour
{
    [SerializeField] private Volume globalVolume;
    [SerializeField] private Slider brightnessSlider;

    private ColorAdjustments colorAdjustments;
    private const string BrightnessPrefKey = "PlayerBrightness";

    private void Start()
    {
        if (globalVolume != null && globalVolume.profile.TryGet(out colorAdjustments))
        {
            float savedBrightness = PlayerPrefs.GetFloat(BrightnessPrefKey, 0f);
            brightnessSlider.value = savedBrightness;
            SetBrightness(savedBrightness);
            brightnessSlider.onValueChanged.AddListener(SetBrightness);
        }
    }

    public void SetBrightness(float value)
    {
        if (colorAdjustments != null)
        {
            colorAdjustments.postExposure.value = value;
            PlayerPrefs.SetFloat(BrightnessPrefKey, value);
            PlayerPrefs.Save();
        }
    }
}

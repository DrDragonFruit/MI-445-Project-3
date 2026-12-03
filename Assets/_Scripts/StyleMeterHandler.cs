using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StyleMeterHandler : MonoBehaviour
{
    //visual stuff (first time commenting my code #theycallme John Coder)
    [SerializeField] private Sprite Generated, Dithered, Crunched, Brushed, Artistic, Stylized, Picteresque;
    [SerializeField] private Image StyleBar;
    [SerializeField] private float generatedMinRange, ditheredMinRange, crunchedMinRange, brushedMinRange, artisticMinRange, stylizedMinRange, picteresqueMinRange;
    [SerializeField] private float MaxStyle;
    private Image StyleMeterText;

    //numbers and math and timers and score calc stuff
    private float score;
    private float scoreGain = 1f;


    void Start()
    {
        StyleMeterText = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        score += scoreGain * Time.deltaTime;
        Debug.Log(score);
        score = Mathf.Clamp(score, 0f, MaxStyle);
        //StyleBar.fillAmount = score;
        UpdateStyleMeter();
    }

    private void UpdateStyleMeter()
    {
        if (score >= generatedMinRange && score < ditheredMinRange)
        {
            StyleMeterText.sprite = Generated;
        }
        else if (score >= ditheredMinRange && score < crunchedMinRange)
        {
            StyleMeterText.sprite = Dithered;
        }
        else if (score >= crunchedMinRange && score < brushedMinRange)
        {
            StyleMeterText.sprite = Crunched;
        }
        else if (score >= brushedMinRange && score < artisticMinRange)
        {
            StyleMeterText.sprite = Brushed;
        }
        else if (score >= artisticMinRange && score < stylizedMinRange)
        {
            StyleMeterText.sprite = Artistic;
        }
        else if (score >= stylizedMinRange && score < picteresqueMinRange)
        {
            StyleMeterText.sprite = Stylized;
        }
        else if (score >= picteresqueMinRange)
        {
            StyleMeterText.sprite = Picteresque;
        }
    }
}

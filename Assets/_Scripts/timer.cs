using System;
using TMPro;
using UnityEngine;

public class timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    private double elapsedTime;

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        TimeSpan time = TimeSpan.FromSeconds(elapsedTime);
        timerText.text = time.ToString(@"mm\:ss\.ff");
    }

    public string GetCurrentTime()
    {
        return timerText.text;
    }
}

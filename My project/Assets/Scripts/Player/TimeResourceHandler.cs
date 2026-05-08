using TMPro;
using UnityEngine;

public class TimeResourceHandler : MonoBehaviour
{
    public TMP_Text timeText;
    public int currentHour;
    public int currentMinute;

    public void Initialise(int hour, int minute)
    {
        currentHour = hour;
        currentMinute = minute;
        UpdateText();
    }

    public void OnChange(int hour, int minute)
    {
        currentHour = hour;
        currentMinute = minute;
        UpdateText();
    }
    
    private void UpdateText()
    {
        timeText.SetText($"{currentHour}:{currentMinute.ToString("00")} heures.");
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

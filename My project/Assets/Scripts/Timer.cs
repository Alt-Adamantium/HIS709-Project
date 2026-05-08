using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{

    [SerializeField]
    private TextMeshProUGUI tMP_Text;

    private float currentTime = 0f;
    private float timeOfDay = 0f;
    private float timeInterval = 0.25f; // 15 minutes

    private const float MIDDAY = 12f;
    private const float MAX_TIME = 24f;

    public float TimeOfDay => timeOfDay;

    private void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        CheckTime();
        currentTime += Time.deltaTime;
    }

    private string GetTimeString()
    {
        string suffix = currentTime >= MIDDAY ? "PM" : "AM";
        
        return $"{currentTime} {suffix}";
    }
    
    private void CheckTime()
    {
        if (Mathf.Abs(timeOfDay) >= MAX_TIME)
        {
            timeOfDay = 0f;
            currentTime = 0f;
        } 
        
        if (Mathf.Abs(currentTime - timeOfDay) > timeInterval)
        {
            timeOfDay += timeInterval;
            tMP_Text.SetText(timeOfDay.ToString());
        }

    }
}

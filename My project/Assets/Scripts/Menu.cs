using System;
using TMPro;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public GameSettings settings;
    public TMP_Text text;
    
    public void PlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main");
    }

    public void ToggleAssessorMode()
    {
        settings.unlockAllJournalEntries = !settings.unlockAllJournalEntries;
        
        SetText();
    }

    void SetText()
    {
        var t = "Assessor Mode: {0}";
        var toggled = settings.unlockAllJournalEntries ? "ON" : "OFF"; 
        text.text = String.Format(t, toggled);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var t = "Assessor Mode: {0}";
        var toggled = settings.unlockAllJournalEntries ? "ON" : "OFF"; 
        text.text = String.Format(t, toggled);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

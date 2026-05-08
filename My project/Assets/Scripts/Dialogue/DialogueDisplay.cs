using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogueDisplay : MonoBehaviour
{
    
    public TMP_Text displayText;
    public GameObject nextButton;
    private ResponseHandler nextButtonHandler;

    public void SetDialogueText(string text)
    {
        displayText.SetText(text);
    }

    public void SetNextButton(UnityAction onClickAction)
    {
        nextButtonHandler.Clear();
        nextButtonHandler.SetUp("", onClickAction);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextButtonHandler = new ResponseHandler(
            nextButton, 
            nextButton.GetComponent<Button>(), 
            nextButton.GetComponentInChildren<TMP_Text>());      
        nextButtonHandler.Clear();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

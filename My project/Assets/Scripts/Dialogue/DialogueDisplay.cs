using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogueDisplay : MonoBehaviour
{
    
    public TMP_Text displayText;
    public GameObject prevButton;
    public GameObject nextButton;
    
    private DialogueManager dialogueManager;
    private DialogueCharacterProfile characterProfile;

    private ResponseHandler nextMessageHandler;
    private ResponseHandler prevMessageHandler;

    
    private int currentMessageIndex = 0;
    private List<string[]> messageLog;
    private List<(UnityAction, UnityAction)> messageLogActions  = new();
    private Coroutine displayTextCoroutine;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        prevMessageHandler = new ResponseHandler(
            prevButton, 
            prevButton.GetComponent<Button>(), 
            prevButton.GetComponentInChildren<TMP_Text>());      
        prevMessageHandler.Clear();

        nextMessageHandler = new ResponseHandler(
            nextButton, 
            nextButton.GetComponent<Button>(), 
            nextButton.GetComponentInChildren<TMP_Text>());      
        nextMessageHandler.Clear();
        
        messageLog = new List<string[]>();
        dialogueManager = GetComponent<DialogueManager>();
        characterProfile = GetComponent<DialogueCharacterProfile>();
    }


    public void ClearMessageLog()
    {
        messageLog.Clear();
        prevMessageHandler.Clear();
        nextMessageHandler.Clear();
    }

    public IEnumerator DisplayMessage(DialogueNode node, float displayCutoff, bool updateActions)
    {
        var message = node.text;
        var character = UpdateCharacterFromNode(node);
        messageLog.Add(new []{ message, character.name, character.characterImgSrc});
        IndexLogActions();

        yield return StartCoroutine(TypeText(message, displayCutoff));
        if  (updateActions && messageLog.Count > 1)
            UpdateDisplay(messageLog[currentMessageIndex], messageLogActions[currentMessageIndex]);
    }
    
    private CharacterData UpdateCharacterFromNode(DialogueNode node)
    {
        var character = dialogueManager.Characters.FirstOrDefault(c => c.id == node.characterId);
        characterProfile.UpdateProfile( character.name, character.characterImgSrc);
        return character;
    }


    private void IndexLogActions()
    {
        messageLogActions.Clear();
        currentMessageIndex = messageLog.Count - 1;
        messageLogActions.Add((null, () =>
        {
            currentMessageIndex++;
            UpdateDisplay(messageLog[currentMessageIndex], messageLogActions[currentMessageIndex]);
        }));

        if (messageLog.Count > 2)
        {
            for (int i = 1; i < currentMessageIndex; i++)
            {
                var previousMessage = messageLog[i-1];
                var nextMessage = messageLog[i+1];
                
                void PrevMessageAction()
                {
                    currentMessageIndex--;
                    UpdateDisplay(previousMessage, messageLogActions[currentMessageIndex]);
                }

                void NextMessageAction()
                {
                    currentMessageIndex++;
                    UpdateDisplay(nextMessage, messageLogActions[currentMessageIndex]);
                }
                
                messageLogActions.Add((PrevMessageAction, NextMessageAction));
            }            
        }

        UnityAction previousAction = null;
        if (messageLogActions.Count > 0)
        {
            previousAction = () =>
            {
                currentMessageIndex--;
                UpdateDisplay(messageLog[^2], messageLogActions[currentMessageIndex]);
            };
        }
        messageLogActions.Add((
            previousAction, 
            null));
    }
    
    void UpdateDisplay(string[] displayInfo, (UnityAction, UnityAction) actions)
    {
        displayText.SetText(displayInfo[0]);
        displayText.maxVisibleCharacters = displayInfo[0].Length;
        
        displayText.ForceMeshUpdate();
        characterProfile.UpdateProfile(displayInfo[1], displayInfo[2]);
        nextMessageHandler.Clear();
        prevMessageHandler.Clear();

        (UnityAction action1, UnityAction action2) = actions;
        if (action1 != null)
        {
            prevMessageHandler.SetUp(action1);            
        }

        if (action2 != null)
        {
            nextMessageHandler.SetUp(action2);            
        }
    }

    IEnumerator TypeText(string message, float cutoff)
    {
        displayText.text = message;
        displayText.ForceMeshUpdate();
        
        int totalCharacters = displayText.textInfo.characterCount;
        float typingSpeed = cutoff /  totalCharacters;
        
        displayText.maxVisibleCharacters = 0;

        for (int i = 0; i <= totalCharacters; i++)
        {
            displayText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
    
    
}

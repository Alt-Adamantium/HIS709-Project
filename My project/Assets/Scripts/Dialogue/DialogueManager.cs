
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class CharacterData
{
    public string id;
    public string name;
    public string characterImgSrc;
}

public class DialogueManager : DataDependentManager
{
    public GameObject dialogueCanvas;
    
    private DialogueResponse dialogueResponse;
    private DialogueDisplay dialogueDisplay;

    
    private const string dialogueDataPath = "config/dialogues.yaml";
    private const string characterDataPath = "config/characters.yaml";
    private List<DialogueNode> dialogData;
    private List<CharacterData> characters;
    
    private Coroutine activeAutoAdvance;
    private DialogueNode currentDialogueNode;
    
    
    public List<DialogueNode> DialogueNodes => dialogData;
    public List<CharacterData> Characters => characters;
    
    public override void OnGameDataLoaded()
    {
        dialogData = GameManager.Instance.GetData<List<DialogueNode>>(dialogueDataPath);
        characters = GameManager.Instance.GetData<List<CharacterData>>(characterDataPath);
    }

    private void Start()
    {
        dialogueResponse = GetComponent<DialogueResponse>();
        dialogueDisplay = GetComponent<DialogueDisplay>();
        
    }

    public IEnumerator StartDialogue(string id)
    {
        dialogueDisplay.ClearMessageLog();
        dialogueCanvas.SetActive(true);
        yield return StartCoroutine(UpdateDialogue(id));
    }

    private IEnumerator UpdateDialogue(string nodeID, string responseID)
    {
        var response = currentDialogueNode?.responses?.Find(r => r.id == responseID);
        if (response != null)
        {
            GetResponseTriggers(response).ForEach(t => GameManager.Instance.OnGameEventTriggered(t));
        }
        yield return StartCoroutine(UpdateDialogue(nodeID));
    }
    
    private IEnumerator UpdateDialogue(string nodeID)
    {
        dialogueResponse.Clear();
        if (currentDialogueNode is { triggersGameEvents: {Count: > 0} } ) 
            currentDialogueNode.triggersGameEvents.ForEach(GameManager.Instance.OnGameEventTriggered);

        if (nodeID.Equals("s00_001"))
        {
            if (currentDialogueNode.HasTriggers)
            {
                currentDialogueNode.triggersGameEvents.ForEach(t => GameManager.Instance.OnGameEventTriggered(t));
            }
            EndDialogue();
            yield return null;
        }
        else
        {
            currentDialogueNode = dialogData.FirstOrDefault(n => n.id == nodeID);

            if (currentDialogueNode.IsChained && currentDialogueNode.autoAdvanceDelay is { } displayCutoff)
            {
                if (activeAutoAdvance != null)
                {
                    StopCoroutine(activeAutoAdvance);
                    activeAutoAdvance = null;
                }
                yield return StartCoroutine(WaitAndAdvance(displayCutoff, currentDialogueNode.nextNodeId));
            }
            else
            {
                yield return StartCoroutine(SetUI(currentDialogueNode));
            }
        }
    }
    
    private IEnumerator SetUI(DialogueNode node)
    {
        yield return StartCoroutine(dialogueDisplay.DisplayMessage(node, 2f, true));
        ConfigureResponses(node);
    }

    private void ConfigureResponses(DialogueNode node)
    {
        if (node.responses is { Count: > 0 })
        {
            dialogueResponse.ShowResponseContainer();
        }
        for (int i = 0; i < dialogueResponse.ResponseHandlers.Length; i++)
        {
            if (i < node.responses.Count)
            {
                Response response = node.responses[i];

                bool requirementsMet = true;
                if (response.requirements is { Count: > 0 })
                {
                    requirementsMet = response.requirements.All(GameManager.Instance.ResourceConditionMet);
                }

                if (requirementsMet)
                {
                    string nextNodeId = response.nextNodeId;
                    string responseID = response.id;
                
                
                    dialogueResponse.ResponseHandlers[i].SetUp(response.text, () =>
                    {
                        if (nextNodeId == "s00_000")
                        {
                            Debug.Log("Conversation Ended.");
                            EndDialogue(response);
                        }
                        else
                        {
                            Debug.Log("Conversation continued");
                            StartCoroutine(UpdateDialogue(nextNodeId, responseID));
                        
                        }
                    });
                }
                else
                {
                    dialogueResponse.ResponseHandlers[i].Clear();
                }

            }
            else
            {
                dialogueResponse.ResponseHandlers[i].Clear();
            }
        }
    }

    private List<GameEventTrigger> GetResponseTriggers(Response response)
    {
        List<GameEventTrigger> triggers = new List<GameEventTrigger>();
        if (response.HasTriggers)
            return response.triggersGameEvents;
        return triggers;
    }

    private void EndDialogue()
    {
        if (currentDialogueNode.HasTriggers)
        {
            foreach (var eventTrigger in currentDialogueNode.triggersGameEvents)
            {
                GameManager.Instance.OnGameEventTriggered(eventTrigger);
            }
        }
        dialogueCanvas.SetActive(false); 
    }

    private void EndDialogue(Response response)
    {
        if (response.HasTriggers)
        {
            foreach (var eventTrigger in response.triggersGameEvents)
            {
                GameManager.Instance.OnGameEventTriggered(eventTrigger);
            }
        }
        dialogueCanvas.SetActive(false); 
    }
    
    private IEnumerator WaitAndAdvance(float delay, string nextID)
    {
        yield return StartCoroutine(dialogueDisplay.DisplayMessage(currentDialogueNode, delay, false));
        yield return new WaitForSeconds(delay);
        yield return UpdateDialogue(nextID);
    }
    
}

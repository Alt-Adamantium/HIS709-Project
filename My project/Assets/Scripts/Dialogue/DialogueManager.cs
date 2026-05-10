
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
    private DialogueCharacterProfile characterProfile;
    
    private const string dialogueDataPath = "config/dialogues.yaml";
    private const string characterDataPath = "config/characters.yaml";
    private List<DialogueNode> dialogData;
    private List<CharacterData> characters;
    [SerializeField] DialogueInitialisation dialogueInitialiser;

    private Coroutine activeAutoAdvance;
    private DialogueNode currentDialogueNode;
    
    
    public List<DialogueNode> DialogueNodes => dialogData;

    public override void OnGameDataLoaded()
    {
        // dialogData = YamlUtils.LoadDatabase<List<DialogueNode>>(dialogueDataPath);
        dialogData = GameManager.Instance.GetData<List<DialogueNode>>(dialogueDataPath);
        // characters = YamlUtils.LoadDatabase<List<CharacterData>>(characterDataPath);
        characters = GameManager.Instance.GetData<List<CharacterData>>(characterDataPath);
    }

    private void Start()
    {
        dialogueResponse = GetComponent<DialogueResponse>();
        dialogueDisplay = GetComponent<DialogueDisplay>();
        characterProfile = GetComponent<DialogueCharacterProfile>();
    }

    public void StartDialogue(string id)
    {
        dialogueCanvas.SetActive(true);
        UpdateDialogue(id);
    }

    private void UpdateDialogue(string nodeID, string responseID)
    {
        var response = currentDialogueNode?.responses?.Find(r => r.id == responseID);
        if (response != null)
        {
            GetResponseTriggers(response).ForEach(t => GameManager.Instance.OnGameEventTriggered(t));
        }
        UpdateDialogue(nodeID);
    }
    
    private void UpdateDialogue(string nodeID)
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
            return;
        }

        currentDialogueNode = dialogData.FirstOrDefault(n => n.id == nodeID);
 
        if (currentDialogueNode.IsChained)
        {
            // dialogueDisplay.SetDialogueText(node.text);
            if (currentDialogueNode.autoAdvanceDelay.HasValue)
            {
                if (activeAutoAdvance != null)
                {
                    StopCoroutine(activeAutoAdvance);
                    activeAutoAdvance = null;
                }
                UpdateCharacterFromNode(currentDialogueNode);
                dialogueDisplay.SetDialogueText(currentDialogueNode.text);
                activeAutoAdvance = StartCoroutine(WaitAndAdvance(currentDialogueNode.autoAdvanceDelay.Value, currentDialogueNode.nextNodeId));    
            }
            else
            {
                dialogueDisplay.SetNextButton(() =>
                {
                    UpdateDialogue(currentDialogueNode.nextNodeId);
                });    
            }
            
        }
        else
        {
            SetUI(currentDialogueNode);
        }
    }
    
    private void SetUI(DialogueNode node)
    {
        UpdateCharacterFromNode(node);
        dialogueDisplay.SetDialogueText(node.text);
        ConfigureResponses(node);
    }

    private void UpdateCharacterFromNode(DialogueNode node)
    {
        var character = characters.FirstOrDefault(c => c.id == node.characterId);
        characterProfile.UpdateProfile(character.name, character.characterImgSrc);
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
                            UpdateDialogue(nextNodeId, responseID);
                        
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
        yield return new WaitForSeconds(delay);
        UpdateDialogue(nextID);
    }
    
}

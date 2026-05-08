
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
    public string source_img;
}

[Serializable]
public class DialogueData
{
    public List<DialogueNode> dialogueNodes;
}

[Serializable]
public class Characters
{
    public List<CharacterData> characters;
}


public class DialogueManager : MonoBehaviour
{
    public GameObject dialogueCanvas;
    
    private DialogueResponse dialogueResponse;
    private DialogueDisplay dialogueDisplay;
    private DialogueCharacterProfile characterProfile;
    
    private const string dialogueDataPath = "Config/dialogues.yaml";
    private const string characterDataPath = "Config/characters.yaml";
    private DialogueData dialogData;
    private Characters characters;
    [SerializeField] DialogueInitialisation dialogueInitialiser;

    private Coroutine activeAutoAdvance;
    private DialogueNode currentDialogueNode;
    
    
    public List<DialogueNode> DialogueNodes => dialogData.dialogueNodes;
    
    private void Awake()
    {
        dialogData = YamlUtils.LoadDatabase<DialogueData>(dialogueDataPath);
        characters = YamlUtils.LoadDatabase<Characters>(characterDataPath);
        
        
    }

    private void Start()
    {
        dialogueResponse = GetComponent<DialogueResponse>();
        dialogueDisplay = GetComponent<DialogueDisplay>();
        characterProfile = GetComponent<DialogueCharacterProfile>();
        // UpdateDialogue(dialogueInitialiser.DialogueId);
        // EndDialogue();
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
        if (currentDialogueNode is { triggers_game_events: {Count: > 0} } ) 
            currentDialogueNode.triggers_game_events.ForEach(GameManager.Instance.OnGameEventTriggered);

        if (nodeID.Equals("s00_001"))
        {
            if (currentDialogueNode.HasTriggers)
            {
                currentDialogueNode.triggers_game_events.ForEach(t => GameManager.Instance.OnGameEventTriggered(t));
            }
            EndDialogue();
            return;
        }

        currentDialogueNode = dialogData.dialogueNodes.FirstOrDefault(n => n.id == nodeID);
 
        if (currentDialogueNode.IsChained)
        {
            // dialogueDisplay.SetDialogueText(node.text);
            if (currentDialogueNode.auto_advance_delay.HasValue)
            {
                if (activeAutoAdvance != null)
                {
                    StopCoroutine(activeAutoAdvance);
                    activeAutoAdvance = null;
                }
                UpdateCharacterFromNode(currentDialogueNode);
                dialogueDisplay.SetDialogueText(currentDialogueNode.text);
                activeAutoAdvance = StartCoroutine(WaitAndAdvance(currentDialogueNode.auto_advance_delay.Value, currentDialogueNode.next_node_id));    
            }
            else
            {
                dialogueDisplay.SetNextButton(() =>
                {
                    UpdateDialogue(currentDialogueNode.next_node_id);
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
        var character = characters.characters.FirstOrDefault(c => c.id == node.character_id);
        characterProfile.UpdateProfile(character.name, character.source_img);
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
                    string nextNodeId = response.next_node_id;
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

    // private void TriggerResponse(Response response)
    // {
    //     if (response.HasTriggers)
    //     {
    //         response.triggers_game_events.ForEach(t => GameManager.Instance.OnGameEventTriggered(t));
    //     }
    //             
    //     var responseTriggers = GetResponseTriggers(response.triggers_game_events);
    //     responseTriggers.ForEach(t => GameManager.Instance.OnGameEventTriggered(t));
    //
    // }

    private List<GameEventTrigger> GetResponseTriggers(Response response)
    {
        List<GameEventTrigger> triggers = new List<GameEventTrigger>();
        if (response.HasTriggers)
            return response.triggers_game_events;
        return triggers;
    }

    private void EndDialogue()
    {
        if (currentDialogueNode.HasTriggers)
        {
            foreach (var eventTrigger in currentDialogueNode.triggers_game_events)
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
            foreach (var eventTrigger in response.triggers_game_events)
            {
                GameManager.Instance.OnGameEventTriggered(eventTrigger);
            }
        }
        dialogueCanvas.SetActive(false); 
    }
    
    private IEnumerator WaitAndAdvance(float delay, string nextID)
    {
        yield return new WaitForSeconds(delay);
        // var node = dialogData.dialogueNodes.FirstOrDefault(n => n.id == nextID);
        UpdateDialogue(nextID);
    }
    
}

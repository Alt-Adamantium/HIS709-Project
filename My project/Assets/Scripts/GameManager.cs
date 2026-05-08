using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public enum EventType
{
    Dialogue,
    Scene,
    Journal,
    Wealth,
    Influence,
    Time,
    Response,
    End
}

public class GameManager : MonoBehaviour
{
    public GameState gameState;
    public GameSettings gameSettings;
    
    public static GameManager Instance { get; private set; }
    
    [SerializeField] SceneManager sceneManager;
    [SerializeField] DialogueManager dialogueManager;
    [SerializeField] JournalManager journalManager;
    [SerializeField] PlayerManager playerManager;
    [SerializeField] GameObject endScreen;

    public GameObject playerInterface;
    
    private List<GameEventTrigger> sceneTriggers  = new();
    private List<GameEventTrigger> dialogueTriggers = new();
    
    private const string NUMERIC_EVENTS_PATH = "Config/GameEvents/numeric_events.yaml";
    private List<NumericEvent> numericEvents;
    
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        gameState.Reset();
        
        numericEvents = new List<NumericEvent>();
        numericEvents = YamlUtils.LoadDatabase<NumericEventData>(NUMERIC_EVENTS_PATH).events;
    }


    private void Start()
    {
        List<Scene> scenes = sceneManager.GetSceneData();
        List<DialogueNode> dialogueNodes = dialogueManager.DialogueNodes;
         
        sceneTriggers = scenes
            .Where(scene => scene.event_triggers is { Count: > 0 })
            .SelectMany(scene => scene.event_triggers)
            .ToList();
        sceneTriggers.ForEach(trigger => gameState.AddEventID(trigger.game_event_type, trigger.game_event_id));        

        var nodeTriggers = dialogueNodes
            .Where(d => d.HasTriggers)
            .SelectMany(d => d.triggers_game_events);
        var responseTriggers = dialogueNodes
            .Where(d => d.responses.Count > 0)
            .SelectMany(d => d.responses)
            .Where(r => r.HasTriggers)
            .SelectMany(r => r.triggers_game_events);
        
        dialogueTriggers = nodeTriggers.Union(responseTriggers).ToList();
        
        dialogueTriggers.ForEach(trigger => gameState.AddEventID(trigger.game_event_type, trigger.game_event_id));
        playerManager.Initialise(gameState.wealth, gameState.influence, gameState.currentHour, gameState.currentMinute);
        if (gameSettings.unlockAllJournalEntries)
        {
            UnlockAllJournalEntries();
        }
    }

    private void UnlockAllJournalEntries()
    {
        var ids = journalManager.JournalEntries;
        ids.ForEach(s =>
        {
            gameState.UpdateEventState(EventType.Journal, s);
        });
        
        journalManager.UnlockJournal();
    }

    public TransitionData OnSceneTriggered(Scene scene)
    {
        var triggers = scene.event_triggers;
        UnityAction onSceneTransition = () =>
        {
            sceneManager.UpdateSceneBackground(scene.background_img);
        };
        
        UnityAction onSceneTransitioned = null;
        triggers.ForEach(trigger => onSceneTransitioned += () =>
        {
            OnGameEventTriggered(trigger);
        });
        
        
        return new TransitionData(
            scene.title,
            "On Scene",
            scene.background_img,
            null,
            onSceneTransition,
            onSceneTransitioned
        );
    }

    private void OnSceneEventTriggered(GameEventTrigger trigger)
    {
        var scene = sceneManager.GetScene(trigger.game_event_id);

        void OnSceneTransition()
        {
            sceneManager.UpdateSceneBackground(scene.background_img);
        }

        UnityAction onSceneTransitioned = null;
        if (scene.event_triggers is { Count: > 0 })
        {
            var triggers = scene.event_triggers;
    
            triggers.ForEach(trigger => onSceneTransitioned += () =>
            {
                OnGameEventTriggered(trigger);
            });

        }


        var transitionData = new TransitionData(
            scene.title,
            "",
            scene.background_img,
            null,
            OnSceneTransition,
            onSceneTransitioned
        );
        
        sceneManager.TransitionToScene(transitionData);
    }

    private void OnJournalEventTriggered(GameEventTrigger trigger)
    {
        journalManager.UpdateJournal(trigger.game_event_id);
    }

    private void OnDialogueEventTriggered(GameEventTrigger trigger)
    {
        var event_id = CheckTriggerConditions(trigger);
        dialogueManager.StartDialogue(event_id);
    }

    public bool ResourceConditionMet(ResourceRequirement requirement)
    {
        if (requirement.requirement_type.Equals(ResourceRequirementType.Influence))
        {
            return gameState.influence >=  requirement.requirement_value;
        }

        return gameState.wealth >= requirement.requirement_value;
    }
    
    private string CheckTriggerConditions(GameEventTrigger trigger)
    {
        if (trigger.conditional_trigger != null)
        {
            var conditions = trigger.conditional_trigger.conditions;
            var resourceConditions = trigger.conditional_trigger.requirements;
            
            
            bool triggerConditionsMet = conditions is not { Count: > 0 } || conditions.All(condition =>
                gameState.HasHappened(condition.game_event_type, condition.game_event_id));

            bool resourceConditionsMet = true;
            if (resourceConditions is { Count: > 0 })
            {
                resourceConditionsMet = resourceConditions.All(ResourceConditionMet);
                Debug.Log(resourceConditionsMet);
            }

            bool conditionsMet = triggerConditionsMet && resourceConditionsMet;
            var value = conditionsMet ? trigger.conditional_trigger.alt_event_id: trigger.game_event_id;
            return value;
        }

        return trigger.game_event_id;
    }

    private void OnWealthEventTriggered(GameEventTrigger trigger)
    {
        NumericEvent numericEvent = numericEvents.Find(e => e.id == trigger.game_event_id);

        gameState.wealth += numericEvent.operation.Equals(Operation.Add) ? numericEvent.value : -numericEvent.value;
        
        playerManager.OnWealthChanged(numericEvent);
    }

    private void OnInfluenceEventTriggered(GameEventTrigger trigger)
    {
        NumericEvent numericEvent = numericEvents.Find(e => e.id == trigger.game_event_id);
        
        gameState.influence += numericEvent.operation.Equals(Operation.Add) ? numericEvent.value : -numericEvent.value;
        
        playerManager.OnInfluenceChanged(numericEvent);
    }

    private void OnTimeEventTriggered(GameEventTrigger trigger)
    {
        NumericEvent numericEvent = numericEvents.Find(e => e.id == trigger.game_event_id);
        playerManager.OnTimeChanged(numericEvent.value, 0);
    }

    private void OnGameEnd(GameEventTrigger trigger)
    {
        playerInterface.SetActive(false);
        endScreen.SetActive(true);
    }
    
    public void OnGameEventTriggered(GameEventTrigger trigger)
    {
        if (gameState.HasHappened(trigger.game_event_type, trigger.game_event_id))
        {
            return;
        }
        
        var key = (trigger.game_event_type, trigger.game_event_id);
        gameState.UpdateEventState(key);
        
        
        switch (trigger.game_event_type)
        {
            case EventType.Scene:
                OnSceneEventTriggered(trigger);
                break;
            case EventType.Journal:
                OnJournalEventTriggered(trigger);
                break;
            case EventType.Dialogue:
                OnDialogueEventTriggered(trigger);
                break;
            case EventType.Influence:
                OnInfluenceEventTriggered(trigger);                
                break;
            case EventType.Wealth:
                OnWealthEventTriggered(trigger);
                break;
            case EventType.Time:
                OnTimeEventTriggered(trigger);
                break;
            case EventType.Response:
                break;
            case EventType.End:
                OnGameEnd(trigger);
                break;
            default:
                break;
        }
    }

    public void TriggerSceneChange(string id)
    {
        var scene = sceneManager.GetScene(id);

        void OnSceneTransition()
        {
            sceneManager.UpdateSceneBackground(scene.background_img);
        }

        
        
        UnityAction onSceneTransitioned = null;
        if (scene.event_triggers is { Count: > 0 })
        {
            onSceneTransitioned += () =>
            {
                playerInterface.SetActive(true);
            };
            foreach (var trigger in scene.event_triggers)
            {
                if (!gameState.HasHappened(trigger))
                {
                    onSceneTransitioned += () =>
                    {
                        OnGameEventTriggered(trigger);
                    };
                }

            }
        }
        
        var transitionData = new TransitionData(
            scene.title,
            "",
            scene.background_img,
            null,
            OnSceneTransition,
            onSceneTransitioned
        );
        
        sceneManager.TransitionToScene(transitionData);
    }
    
}

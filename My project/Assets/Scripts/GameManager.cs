using System;
using System.Collections;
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

public class DataLoader
{
    // Used by Journal
    private const string JournalDataPath = "config/journal.yaml";
    private const string CharacterAttributesPath = "config/character_attributes.yaml";
    private const string EventAttributesPath = "config/event_attributes.yaml";

    // Used by Dialogue
    private const string DialogueDataPath = "config/dialogues.yaml";
    private const string CharacterDataPath = "config/characters.yaml";
    
    // Used by Scene
    private const string SceneDataPath = "config/scenes.yaml";
    
    
    private const string NumericEventsPath = "config/numeric_events.yaml";
    
    
    private static readonly Dictionary<string, Type> PathToTypeDictionary = new()
    {
        {JournalDataPath, typeof(List<JournalEntry>)},
        {CharacterAttributesPath, typeof(List<CharacterAttributes>)},
        {EventAttributesPath, typeof(List<EventAttributes>)},
        {DialogueDataPath, typeof(List<DialogueNode>)},
        {CharacterDataPath, typeof(List<CharacterData>)},
        {SceneDataPath, typeof(List<Scene>)},
        {NumericEventsPath, typeof(List<NumericEvent>)},
    };

    private readonly Dictionary<(string, Type), object> PathToDataDictionary = new ();
    
    public DataLoader()
    {
        
    }

    public IEnumerator LoadDataAsync()
    {
        foreach (var path in PathToTypeDictionary.Keys)
        {
            Type dataType = PathToTypeDictionary[path];

            void OnDataLoaded(object o)
            {
                var key = (path, dataType);
                PathToDataDictionary.TryAdd(key, o);
            }

            yield return YamlUtils.LoadDatabase(path, dataType, OnDataLoaded);
        }
    }

    public T GetData<T>(string id)
    {
        var key = (id, PathToTypeDictionary[id]);
        return (T)PathToDataDictionary[key];
    }
    
}

public abstract class DataDependentManager : MonoBehaviour
{
    public abstract void OnGameDataLoaded();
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
    
    private const string NUMERIC_EVENTS_PATH = "config/numeric_events.yaml";
    private List<NumericEvent> numericEvents;
    private DataLoader dataLoader;
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        gameState.Reset();

        dataLoader = new DataLoader();

    }

    public T GetData<T>(string id)
    {
        return dataLoader.GetData<T>(id);
    }
    
    private IEnumerator Start()
    {
        yield return StartCoroutine(dataLoader.LoadDataAsync());
        foreach (var manager in gameObject.GetComponentsInChildren<DataDependentManager>())
        {
            manager.OnGameDataLoaded();
            Debug.Log($"Game Data loaded for {manager.GetType().Name}");
        }
        
        
        numericEvents = dataLoader.GetData<List<NumericEvent>>(NUMERIC_EVENTS_PATH);
        
        
        List<Scene> scenes = sceneManager.GetSceneData();
        List<DialogueNode> dialogueNodes = dialogueManager.DialogueNodes;
         
        sceneTriggers = scenes
            .Where(scene => scene.eventTriggers is { Count: > 0 })
            .SelectMany(scene => scene.eventTriggers)
            .ToList();
        sceneTriggers.ForEach(trigger => gameState.AddEventID(trigger.gameEventType, trigger.gameEventId));        

        var nodeTriggers = dialogueNodes
            .Where(d => d.HasTriggers)
            .SelectMany(d => d.triggersGameEvents);
        var responseTriggers = dialogueNodes
            .Where(d => d.responses.Count > 0)
            .SelectMany(d => d.responses)
            .Where(r => r.HasTriggers)
            .SelectMany(r => r.triggersGameEvents);
        
        dialogueTriggers = nodeTriggers.Union(responseTriggers).ToList();
        
        dialogueTriggers.ForEach(trigger => gameState.AddEventID(trigger.gameEventType, trigger.gameEventId));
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
        var triggers = scene.eventTriggers;
        UnityAction onSceneTransition = () =>
        {
            sceneManager.UpdateSceneBackground(scene.backgroundImgSrc);
        };
        
        UnityAction onSceneTransitioned = null;
        triggers.ForEach(trigger => onSceneTransitioned += () =>
        {
            OnGameEventTriggered(trigger);
        });
        
        
        return new TransitionData(
            scene.title,
            "On Scene",
            scene.backgroundImgSrc,
            null,
            onSceneTransition,
            onSceneTransitioned
        );
    }

    private void OnSceneEventTriggered(GameEventTrigger trigger)
    {
        var scene = sceneManager.GetScene(trigger.gameEventId);

        void OnSceneTransition()
        {
            sceneManager.UpdateSceneBackground(scene.backgroundImgSrc);
        }

        UnityAction onSceneTransitioned = null;
        if (scene.eventTriggers is { Count: > 0 })
        {
            var triggers = scene.eventTriggers;
    
            triggers.ForEach(trigger => onSceneTransitioned += () =>
            {
                OnGameEventTriggered(trigger);
            });

        }


        var transitionData = new TransitionData(
            scene.title,
            "",
            scene.backgroundImgSrc,
            null,
            OnSceneTransition,
            onSceneTransitioned
        );
        
        sceneManager.TransitionToScene(transitionData);
    }

    private void OnJournalEventTriggered(GameEventTrigger trigger)
    {
        journalManager.UpdateJournal(trigger.gameEventId);
    }

    private void OnDialogueEventTriggered(GameEventTrigger trigger)
    {
        var event_id = CheckTriggerConditions(trigger);
        dialogueManager.StartDialogue(event_id);
    }

    public bool ResourceConditionMet(ResourceRequirement requirement)
    {
        if (requirement.requirementType.Equals(ResourceRequirementType.Influence))
        {
            return gameState.influence >=  requirement.requirementValue;
        }

        return gameState.wealth >= requirement.requirementValue;
    }
    
    private string CheckTriggerConditions(GameEventTrigger trigger)
    {
        if (trigger.conditionalTrigger != null)
        {
            var conditions = trigger.conditionalTrigger.conditions;
            var resourceConditions = trigger.conditionalTrigger.requirements;
            
            
            bool triggerConditionsMet = conditions is not { Count: > 0 } || conditions.All(condition =>
                gameState.HasHappened(condition.gameEventType, condition.gameEventId));

            bool resourceConditionsMet = true;
            if (resourceConditions is { Count: > 0 })
            {
                resourceConditionsMet = resourceConditions.All(ResourceConditionMet);
                Debug.Log(resourceConditionsMet);
            }

            bool conditionsMet = triggerConditionsMet && resourceConditionsMet;
            var value = conditionsMet ? trigger.conditionalTrigger.altEventId: trigger.gameEventId;
            return value;
        }

        return trigger.gameEventId;
    }

    private void OnWealthEventTriggered(GameEventTrigger trigger)
    {
        NumericEvent numericEvent = numericEvents.Find(e => e.id == trigger.gameEventId);

        gameState.wealth += numericEvent.operation.Equals(Operation.Add) ? numericEvent.value : -numericEvent.value;
        
        playerManager.OnWealthChanged(numericEvent);
    }

    private void OnInfluenceEventTriggered(GameEventTrigger trigger)
    {
        NumericEvent numericEvent = numericEvents.Find(e => e.id == trigger.gameEventId);
        
        gameState.influence += numericEvent.operation.Equals(Operation.Add) ? numericEvent.value : -numericEvent.value;
        
        playerManager.OnInfluenceChanged(numericEvent);
    }

    private void OnTimeEventTriggered(GameEventTrigger trigger)
    {
        NumericEvent numericEvent = numericEvents.Find(e => e.id == trigger.gameEventId);
        playerManager.OnTimeChanged(numericEvent.value, 0);
    }

    private void OnGameEnd(GameEventTrigger trigger)
    {
        playerInterface.SetActive(false);
        endScreen.SetActive(true);
    }
    
    public void OnGameEventTriggered(GameEventTrigger trigger)
    {
        if (gameState.HasHappened(trigger.gameEventType, trigger.gameEventId))
        {
            return;
        }
        
        var key = (game_event_type: trigger.gameEventType, game_event_id: trigger.gameEventId);
        gameState.UpdateEventState(key);
        
        
        switch (trigger.gameEventType)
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
            sceneManager.UpdateSceneBackground(scene.backgroundImgSrc);
        }

        
        
        UnityAction onSceneTransitioned = null;
        if (scene.eventTriggers is { Count: > 0 })
        {
            onSceneTransitioned += () =>
            {
                playerInterface.SetActive(true);
            };
            foreach (var trigger in scene.eventTriggers)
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
            scene.backgroundImgSrc,
            null,
            OnSceneTransition,
            onSceneTransitioned
        );
        
        sceneManager.TransitionToScene(transitionData);
    }
    
}

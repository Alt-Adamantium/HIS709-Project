using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;


[System.Serializable]
public class Dialogue
{
    public string id;
}

[System.Serializable]
public class ResponseRequirement
{
    public string type;
    public float value;
}

[System.Serializable]
public class Response
{
    public string id;
    public string text;
    public string next_node_id;
    [CanBeNull] public List<ResourceRequirement> requirements;
    [CanBeNull] public List<GameEventTrigger> triggers_game_events;

    public bool HasTriggers => triggers_game_events is { Count: > 0 };
        
}

[System.Serializable]
public class DialogueRequirement
{
    public string requirement_type;
    public string requirement_id;
}

public enum ResourceRequirementType
{
    Wealth,
    Influence
}

[System.Serializable]
public class ResourceRequirement
{
    public ResourceRequirementType requirement_type;
    public Operation requirement_operation;
    public int requirement_value;
}

[System.Serializable]
public class TriggerEvent
{
    public EventType game_event_type;
    public string game_event_id;
}

[System.Serializable]
public class ConditionalTrigger
{
    public string alt_event_id;
    [CanBeNull] public List<TriggerEvent> conditions;
    [CanBeNull] public List<ResourceRequirement> requirements;
}

[System.Serializable]
public class GameEventTrigger
{
    public EventType game_event_type;
    public string game_event_id;
    [CanBeNull] public ConditionalTrigger conditional_trigger;
}

[System.Serializable]
public class DialogueNode
{
    public string id;
    public string character_id;
    public string text;
    public List<Response> responses = new List<Response>();
    [CanBeNull] public string next_node_id;
    public float? auto_advance_delay;
    [CanBeNull] public List<DialogueRequirement> requirements;
    [CanBeNull] public List<GameEventTrigger> triggers_game_events;
    
    public bool IsChained => !string.IsNullOrEmpty(next_node_id);
    
    public bool HasTriggers => triggers_game_events is { Count: > 0 };
    
}

[System.Serializable]
public class Scene
{
    public string id;
    public string title;
    public string background_img;
    [CanBeNull] public List<GameEventTrigger> event_triggers;
}

[System.Serializable]
public class SceneData
{
    public List<Scene> scenes;
}

public enum Operation
{
    Add,
    Subtract,
    GreaterThan,
    LessThan
}

[System.Serializable]
public class NumericEvent
{
    public string id;
    public Operation operation;
    public int value;
}

[System.Serializable]
public class NumericEventData
{
    public List<NumericEvent> events;
}
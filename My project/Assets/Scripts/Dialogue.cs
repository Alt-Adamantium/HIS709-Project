using System.Collections.Generic;
using JetBrains.Annotations;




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
    public string nextNodeId;
    [CanBeNull] public List<ResourceRequirement> requirements;
    [CanBeNull] public List<GameEventTrigger> triggersGameEvents;

    public bool HasTriggers => triggersGameEvents is { Count: > 0 };
        
}
//
// [System.Serializable]
// public class DialogueRequirement
// {
//     public string requirementType;
//     public string requirementId;
// }

public enum ResourceRequirementType
{
    Wealth,
    Influence
}

[System.Serializable]
public class ResourceRequirement
{
    public ResourceRequirementType requirementType;
    public Operation requirementOperation;
    public int requirementValue;
}

[System.Serializable]
public class TriggerEvent
{
    public EventType gameEventType;
    public string gameEventId;
}

[System.Serializable]
public class ConditionalTrigger
{
    public string altEventId;
    [CanBeNull] public List<TriggerEvent> conditions;
    [CanBeNull] public List<ResourceRequirement> requirements;
}

[System.Serializable]
public class GameEventTrigger
{
    public EventType gameEventType;
    public string gameEventId;
    [CanBeNull] public ConditionalTrigger conditionalTrigger;
}

[System.Serializable]
public class DialogueNode
{
    public string id;
    public string characterId;
    public string text;
    public List<Response> responses = new List<Response>();
    [CanBeNull] public string nextNodeId;
    public float? autoAdvanceDelay;
    // [CanBeNull] public List<DialogueRequirement> requirements;
    [CanBeNull] public List<GameEventTrigger> triggersGameEvents;
    
    public bool IsChained => !string.IsNullOrEmpty(nextNodeId);
    
    public bool HasTriggers => triggersGameEvents is { Count: > 0 };
    
}

[System.Serializable]
public class Scene
{
    public string id;
    public string title;
    public string backgroundImgSrc;
    [CanBeNull] public List<GameEventTrigger> eventTriggers;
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

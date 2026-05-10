using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameState", menuName = "Scriptable Objects/GameState")]
public class GameState : ScriptableObject
{

    public int wealth = 2000;
    public int influence = 0;
    public int currentHour = 9;
    public int currentMinute = 30;
    
    public List<string> triggeredIDs = new List<string>();
    
    private Dictionary<(EventType eventType, string eventId), bool> eventStates = new Dictionary<(EventType, string), bool>();

    public void AddEventID(EventType eventType, string eventID)
    {
        var key = (eventType, eventID);
        eventStates.TryAdd(key, false);
    }
    
    public void AddEventIDs(List<(EventType, string)> eventIDs)
    {
        eventIDs.ForEach(eventID => { eventStates.TryAdd(eventID, false); });
    }

    public void UpdateEventState((EventType,string) eventID)
    {
        eventStates[eventID] = true;
    }

    public void UpdateEventState(EventType eventType, string eventID)
    {
        var key = (eventType, eventID);
        if (eventStates.ContainsKey(key))
        {
            eventStates[key] = true;
        }
    }
    
    public bool HasHappened((EventType,string) id) => eventStates[id];

    public bool HasHappened(GameEventTrigger trigger)
    {
        var key = (game_event_type: trigger.gameEventType, game_event_id: trigger.gameEventId);
        return eventStates[key];
    }
    
    public bool HasHappened(EventType event_type, string event_id)
    {
        var key =  (event_type, event_id);
        return eventStates[key];
    }
    
    public void Reset()
    {
        wealth = 2000;
        influence = 0;
        currentHour = 9;
        currentMinute = 30;
        triggeredIDs.Clear();
        eventStates.Clear();
    }
}

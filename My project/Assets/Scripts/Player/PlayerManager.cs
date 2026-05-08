using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    
    [SerializeField] NumericResourceHandler wealthHandler;
    [SerializeField] NumericResourceHandler influenceHandler;
    [SerializeField] TimeResourceHandler timeHandler;
    
    private const string NUMERIC_EVENTS_PATH = "Config/GameEvents/numeric_events.yaml";
    private List<NumericEvent> events;

    private void Awake()
    {
        events = new List<NumericEvent>();
        events = YamlUtils.LoadDatabase<NumericEventData>(NUMERIC_EVENTS_PATH).events;
    }

    public void Initialise(int wealth, int influence, int hour, int minute)
    {
        wealthHandler.Initialise(wealth);
        influenceHandler.Initialise(influence);
        timeHandler.Initialise(hour, minute);
    }
    //
    // public void OnNumericEventTriggered(GameEventTrigger trigger)
    // {
    //     NumericEvent numericEvent = events.Find(e => e.id == trigger.game_event_id);
    //     if (trigger.game_event_type.Equals(EventType.Influence))
    //         OnInfluenceChanged(numericEvent);
    //     else if (trigger.game_event_type.Equals(EventType.Wealth))
    //         OnWealthChanged(numericEvent);
    // }
    
    public void OnWealthChanged(NumericEvent wealthEvent)
    {
        wealthHandler.OnChange(wealthEvent.value, wealthEvent.operation);
    }

    public void OnInfluenceChanged(NumericEvent influenceEvent)
    {
        influenceHandler.OnChange(influenceEvent.value, influenceEvent.operation);
    }

    public void OnTimeChanged(int hour, int minute)
    {
        timeHandler.OnChange(hour, minute);
    }
    
}

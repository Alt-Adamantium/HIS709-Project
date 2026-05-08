using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    
    [SerializeField] NumericResourceHandler wealthHandler;
    [SerializeField] NumericResourceHandler influenceHandler;
    [SerializeField] TimeResourceHandler timeHandler;
    

    public void Initialise(int wealth, int influence, int hour, int minute)
    {
        wealthHandler.Initialise(wealth);
        influenceHandler.Initialise(influence);
        timeHandler.Initialise(hour, minute);
    }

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

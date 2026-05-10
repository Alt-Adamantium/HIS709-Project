using System;
using System.Collections;
using System.Collections.Generic;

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
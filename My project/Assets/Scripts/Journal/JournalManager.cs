using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum JournalEntryType
{
    Characters,
    Events,
    Concepts
}

public class JournalManager : MonoBehaviour
{
    
    [SerializeField] GameObject journalGameObject;
    [SerializeField] CanvasGroup journalUpdatedMessage;
    [SerializeField] ViewManager viewManager;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip audioClip;
    
    private const string JOURNAL_DATA_PATH = "Config/journal.yaml";
    private const string CHARACTER_ATTRIBTUES_PATH = "Config/character_attributes.yaml";
    private const string EVENT_ATTRIBUTES_PATH = "Config/event_attributes.yaml";
    
    private JournalData journalData;
    private CharacterAttributesData characterAttributesData;
    private EventAttributesData eventAttributesData;
    
    private List<JournalEntry> journalEntries;
    public List<string> JournalEntries => journalEntries.Select(e => e.entry_id).ToList();
    private List<CharacterEntry> characterEntries = new();
    private List<EventEntry> eventEntries = new();
    private List<ConceptEntry> conceptEntries = new();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        journalData = YamlUtils.LoadDatabase<JournalData>(JOURNAL_DATA_PATH);
        characterAttributesData = YamlUtils.LoadDatabase<CharacterAttributesData>(CHARACTER_ATTRIBTUES_PATH);
        var characterAttributes = characterAttributesData.characterAttributes.ToDictionary(d => d.journal_id, d => d);
        eventAttributesData = YamlUtils.LoadDatabase<EventAttributesData>(EVENT_ATTRIBUTES_PATH);
        var eventAttributes = eventAttributesData.eventAttributes.ToDictionary(d => d.journal_id, d => d);
        
        journalEntries = new List<JournalEntry>();
        for (int i = 0; i < journalData.journalEntries.Count; i++)
        {
            var journalEntry = journalData.journalEntries[i];
            if (journalEntry.entry_type == JournalEntryType.Characters)
            {
                var characterEntry = new CharacterEntry(journalEntry, characterAttributes[journalEntry.entry_id]);
                journalEntries.Add(characterEntry);
            } 
            else if (journalEntry.entry_type == JournalEntryType.Events)
            {
                var eventEntry = new EventEntry(journalEntry, eventAttributes[journalEntry.entry_id]);
                journalEntries.Add(eventEntry);
            }
            else
            {
                var conceptEntry = new ConceptEntry(journalEntry);
                journalEntries.Add(conceptEntry);
            }
        }

        // characterEntries = FilterJournalEntries<CharacterEntry>();
        // characterEntries = journalEntries.
        // eventEntries = FilterJournalEntries<EventEntry>();
        // conceptEntries = FilterJournalEntries<ConceptEntry>();
        
    }

    private void Start()
    {
        GetComponent<ViewManager>().Build(
            characterEntries,
            eventEntries,
            conceptEntries);
    }

    public T GetJournalEntry<T>(string entryId) where T : JournalEntry
    {
        return journalEntries.FirstOrDefault(e => e.entry_id == entryId) as T;
        // if (typeof(T) == typeof(CharacterEntry))
        // {
        //     return characterEntries[entryId] as T;
        // }
        // else if (typeof(T) == typeof(EventEntry))
        // {
        //     return eventEntries[entryId] as T;
        // }
        // else
        // {
        //     return conceptEntries[entryId] as T;
        // }
    }

    // private Dictionary<string, T> FilterJournalEntries<T>() where T : JournalEntry
    // {
    //     var entries = journalEntries
    //         .Where(e => e.GetType() == typeof(T))
    //         .ToList()
    //         .ToDictionary(e => e.entry_id, e => e as T);
    //     Debug.Log($"Loaded {entries.Count} {typeof(T)} entries.");
    //     return entries;
    // }
    //
    public void OpenJournal()
    {
        journalGameObject.SetActive(true);
    }

    public void CloseJournal()
    {
        journalGameObject.SetActive(false);
    }

    public void UpdateJournal(string entryID)
    {
        var entry = journalEntries.Find(e => e.entry_id == entryID);
        StartCoroutine(UpdateEntry(entry));
    }

    public void UnlockJournal()
    {
        StartCoroutine(UpdateEntryAll());
    }

    
    private void UnlockEntry(JournalEntry entry)
    {
        switch (entry.entry_type)
        {
            case JournalEntryType.Characters:
                characterEntries.Add(entry as CharacterEntry);
                break;
            case JournalEntryType.Events:
                eventEntries.Add(entry as EventEntry);
                break;
            case JournalEntryType.Concepts:
                conceptEntries.Add(entry as ConceptEntry);
                break;
        }
    }
    
    private IEnumerator UpdateEntry(JournalEntry entry)
    {
        audioSource.PlayOneShot(audioClip);
        UnlockEntry(entry);
        yield return StartCoroutine(Fade(0, 1));
        
        viewManager.Build(characterEntries, eventEntries, conceptEntries);
        yield return new WaitForSeconds(3);
        
        yield return StartCoroutine(Fade(1, 0));
        
    }
    
    private IEnumerator UpdateEntryAll()
    {
        audioSource.PlayOneShot(audioClip);
        
        journalEntries.ForEach(UnlockEntry);
        
        yield return StartCoroutine(Fade(0, 1));
        
        viewManager.Build(characterEntries, eventEntries, conceptEntries);
        yield return new WaitForSeconds(3);
        
        yield return StartCoroutine(Fade(1, 0));
        
    }
    
    private IEnumerator Fade(float start, float end)
    {
        float elapsed = 0;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            journalUpdatedMessage.alpha = Mathf.Lerp(start, end, elapsed / 1f);
            yield return null;
        }
        journalUpdatedMessage.alpha = end;
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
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
    
    private List<JournalEntry> journalData;
    private List<CharacterAttributes> characterAttributesData;
    private List<EventAttributes> eventAttributesData;
    
    private List<JournalEntry> journalEntries;
    public List<string> JournalEntries => journalEntries.Select(e => e.entry_id).ToList();
    private List<CharacterEntry> characterEntries = new();
    private List<EventEntry> eventEntries = new();
    private List<ConceptEntry> conceptEntries = new();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        journalData = YamlUtils.LoadDatabase<List<JournalEntry>>(JOURNAL_DATA_PATH);
        characterAttributesData = YamlUtils.LoadDatabase<List<CharacterAttributes>>(CHARACTER_ATTRIBTUES_PATH);
        var characterAttributes = characterAttributesData.ToDictionary(d => d.journal_id, d => d);
        eventAttributesData = YamlUtils.LoadDatabase<List<EventAttributes>>(EVENT_ATTRIBUTES_PATH);
        var eventAttributes = eventAttributesData.ToDictionary(d => d.journal_id, d => d);
        
        journalEntries = new List<JournalEntry>();
        for (int i = 0; i < journalData.Count; i++)
        {
            var journalEntry = journalData[i];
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
    }

    public void OpenJournal()
    {
        journalGameObject.SetActive(true);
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

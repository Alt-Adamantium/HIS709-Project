using System.Collections.Generic;
using Unity.VisualScripting;

[System.Serializable]
public class CharacterAttributes
{
    public string journal_id;
    public string influence_level;
    public string title;
    public string date_of_birth;
    public string age;
}

[System.Serializable]
public class EventAttributes
{
    public string journal_id;
    public string event_date;
}

[System.Serializable]
public class JournalEntry
{
    public string entry_id;
    public string entry_title;
    public JournalEntryType entry_type;
    public string entry_content;
    public string source_img;
}

[System.Serializable]
public class JournalData
{
    public List<JournalEntry> journalEntries;
}

[System.Serializable]
public class CharacterAttributesData
{
    public List<CharacterAttributes> characterAttributes;
}

[System.Serializable]
public class EventAttributesData
{
    public List<EventAttributes> eventAttributes;
}

public class CharacterEntry : JournalEntry
{
    public string influence_level;
    public string title;
    public string date_of_birth;
    public string age;
    
    public CharacterEntry(JournalEntry entry, CharacterAttributes attributes)
    {
        this.entry_id = entry.entry_id;
        this.entry_title = entry.entry_title;
        this.entry_type = entry.entry_type;
        this.entry_content = entry.entry_content;
        this.source_img = entry.source_img;
        
        this.influence_level = attributes.influence_level;
        this.date_of_birth = attributes.date_of_birth;
        this.age = attributes.age;
        this.title = attributes.title;
        
    }
}

public class EventEntry: JournalEntry
{
    public string event_date;

    public EventEntry(JournalEntry entry, EventAttributes attributes)
    {
        this.entry_id = entry.entry_id;
        this.entry_title = entry.entry_title;
        this.entry_type = entry.entry_type;
        this.entry_content = entry.entry_content;
        this.source_img = entry.source_img;
        this.event_date = attributes.event_date;
    }
}

public class ConceptEntry : JournalEntry
{
    public ConceptEntry(JournalEntry entry)
    {
        this.entry_id = entry.entry_id;
        this.entry_title = entry.entry_title;
        this.entry_type = entry.entry_type;
        this.entry_content = entry.entry_content;
        this.source_img = entry.source_img;
    }
}
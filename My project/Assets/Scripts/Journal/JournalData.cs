using System.Collections.Generic;
using Unity.VisualScripting;

[System.Serializable]
public class CharacterAttributes
{
    public string journalId;
    public string influenceLevel;
    public string title;
    public string dateOfBirth;
    public string age;
}

[System.Serializable]
public class EventAttributes
{
    public string journalId;
    public string eventDate;
}

[System.Serializable]
public class JournalEntry
{
    public string entryId;
    public string entryTitle;
    public JournalEntryType entryType;
    public string entryContent;
    public string entrySrcImg;

    public JournalEntry()
    {
        
    }
    
    public JournalEntry(string entryId, string entryTitle, JournalEntryType entryType, string entryContent, string entrySrcImg)
    {
        this.entryId = entryId;
        this.entryTitle = entryTitle;
        this.entryType = entryType;
        this.entryContent = entryContent;
        this.entrySrcImg = entrySrcImg;
    }

    public JournalEntry(JournalEntry entry)
    {
        entryId = entry.entryId;
        entryTitle = entry.entryTitle;
        entryType = entry.entryType;
        entryContent = entry.entryContent;
        entrySrcImg = entry.entrySrcImg;
    }
    
}

public class CharacterEntry : JournalEntry
{
    public string influenceLevel;
    public string title;
    public string dateOfBirth;
    public string age;
    
    public CharacterEntry(JournalEntry entry, CharacterAttributes attributes) : base(entry)
    {
        influenceLevel = attributes.influenceLevel;
        dateOfBirth = attributes.dateOfBirth;
        age = attributes.age;
        title = attributes.title;
    }

}

public class EventEntry: JournalEntry
{
    public string eventDate;

    public EventEntry(JournalEntry entry, EventAttributes attributes) : base(entry)
    {
        eventDate = attributes.eventDate;
    }
}

public class ConceptEntry : JournalEntry
{
    public ConceptEntry(JournalEntry entry) :  base(entry)
    {
        
    }
}
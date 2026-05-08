using TMPro;
using UnityEngine;

public class ConceptEntryView : EntryView
{
    

    public override void UpdateEntry(string entryId)
    {
        JournalEntry entry = journalManager.GetJournalEntry<ConceptEntry>(entryId);
        Debug.Log(entry);
        UpdateBaseView(entry);
    }
}

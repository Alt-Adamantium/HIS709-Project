using TMPro;
using UnityEngine;

public class EventEntryView : EntryView
{

    [SerializeField] private TMP_Text dateText;

    public override void UpdateEntry(string entryId)
    {
        EventEntry entry = journalManager.GetJournalEntry<EventEntry>(entryId);
        UpdateBaseView(entry);
        dateText.SetText(entry.event_date);
    }
}

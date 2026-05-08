using TMPro;
using UnityEngine;

public class CharacterEntryView : EntryView
{
    
    [SerializeField]
    private TMP_Text influenceLevelText;
    
    [SerializeField]
    private TMP_Text birthDateText;
    
    [SerializeField]
    private TMP_Text characterAgeText;
    
    [SerializeField]
    private TMP_Text characterTitleText;
    
    public override void UpdateEntry(string entryId)
    {
        CharacterEntry entry = journalManager.GetJournalEntry<CharacterEntry>(entryId);
        
        UpdateBaseView(entry);
        influenceLevelText.SetText(entry.influence_level);
        characterAgeText.SetText(entry.age);
        characterTitleText.SetText(entry.title);
        birthDateText.SetText(entry.date_of_birth);
        
    }
}

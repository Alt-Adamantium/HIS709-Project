using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class EntryView : MonoBehaviour
{
    [SerializeField] protected TMP_Text entryTitle;

    [SerializeField] protected Image entryImage;
    
    [SerializeField] protected TMP_Text entryContents;

    [SerializeField] protected JournalManager journalManager;
    
    public abstract void UpdateEntry(string entryId);

    protected void UpdateBaseView(JournalEntry entry)
    {
        entryTitle.SetText(entry.entryTitle);
        var image = Resources.Load<Sprite>(entry.entrySrcImg);
        entryImage.sprite = image;
        entryContents.SetText(entry.entryContent);
    }
    
}

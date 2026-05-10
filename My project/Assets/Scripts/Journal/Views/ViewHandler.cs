using UnityEngine;

public class ViewHandler : MonoBehaviour
{
    protected CharacterEntryView characterEntryView;
    protected EventEntryView eventEntryView;
    protected ConceptEntryView conceptEntryView;
    
    [SerializeField] protected GameObject characterPageView;
    [SerializeField] protected GameObject eventPageView;
    [SerializeField] protected GameObject conceptPageView;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        characterEntryView = gameObject.GetComponent<CharacterEntryView>();
        eventEntryView = gameObject.GetComponent<EventEntryView>();
        conceptEntryView = gameObject.GetComponent<ConceptEntryView>();
        // ClearViews();
    }

    public virtual void ShowEntry(JournalEntry entry)
    {
        ClearViews();
        if (entry is CharacterEntry)
        {
            SetCharacterEntryView(entry.entryId);
        } else if (entry is EventEntry)
        {
            SetEventEntryView(entry.entryId);
        }
        else
        {
            SetConceptEntryView(entry.entryId);
        }
    }
    
    private void SetCharacterEntryView(string entryId)
    {
        characterEntryView.UpdateEntry(entryId);
        characterPageView.SetActive(true);
    }

    private void SetEventEntryView(string entryId)
    {
        eventPageView.SetActive(true);
        eventEntryView.UpdateEntry(entryId);
    }

    private void SetConceptEntryView(string entryId)
    {
        conceptPageView.SetActive(true);
        conceptEntryView.UpdateEntry(entryId);
    }
    
    public virtual void ClearViews()
    {
        characterPageView.SetActive(false);
        eventPageView.SetActive(false);
        conceptPageView.SetActive(false);
    }

    
    
}

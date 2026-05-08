using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Journal.Views;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class JournalView
{
    [CanBeNull] public string heading;
    public JournalEntry leftEntry;
    [CanBeNull] public JournalEntry rightEntry;
    public bool isSectionHeader;
}

public class ViewManager : MonoBehaviour
{

    [SerializeField] private LeftViewHandler leftView;
    [SerializeField] private RightViewHandler rightView;

    [SerializeField] Button previousButton;
    [SerializeField] Button nextButton;

    private int currentPageIndex = 0;

    private List<JournalView> views = new List<JournalView>();

    public void Build(
        List<CharacterEntry> characterEntries, 
        List<EventEntry> eventEntries, 
        List<ConceptEntry> conceptEntries)
    {
        BuildJournalViews(characterEntries, eventEntries, conceptEntries);
        UpdateViews();
    }
    
    private void BuildJournalViews(
        List<CharacterEntry> characterEntries, 
        List<EventEntry> eventEntries, 
        List<ConceptEntry> conceptEntries)
    {
        views.Clear();
        views.Add(new JournalView { isSectionHeader = true });
        BuildSectionViews("Characters", characterEntries.Cast<JournalEntry>().ToList());  
        BuildSectionViews("Events", eventEntries.Cast<JournalEntry>().ToList());  
        BuildSectionViews("Concepts", conceptEntries.Cast<JournalEntry>().ToList());  
    }

    private void BuildSectionViews(string heading, List<JournalEntry> entries)
    {
        JournalView view = new JournalView
        {
            heading = heading,
            isSectionHeader = true
        };
        if (entries.Count > 0)
        {
            view.rightEntry = entries[0];
        }
        views.Add(view);

        for (int i = 1; i < entries.Count; i+=2)
        {
            views.Add(new JournalView
            {
                leftEntry = entries[i],
                rightEntry = (i + 1 < entries.Count) ? entries[i + 1] : null
            });
        }
        
    }

    private void UpdateViews()
    {
        JournalView currentView = views[currentPageIndex];
        leftView.ClearViews();
        rightView.ClearViews();
        if (currentPageIndex == 0)
        {
            ClearButton(previousButton);
            SetButton(nextButton, NextPage);
            leftView.ShowPlayerProfile();
            rightView.ShowTableOfContents();
        } 
        else if (currentView.isSectionHeader)
        {
            SetButton(previousButton, PreviousPage);
            leftView.ShowSectionHeading(currentView.heading);
            UpdateRightEntry(currentView);
            
            if (currentPageIndex < views.Count - 1)
            {
                SetButton(nextButton, NextPage);
            }
            else
            {
                ClearButton(nextButton);
            }
            
        }
        else
        {
            SetButton(previousButton, PreviousPage);
            leftView.ShowEntry(currentView.leftEntry);
            if (currentPageIndex < views.Count -1 )
            {
                SetButton(nextButton, NextPage);
                UpdateRightEntry(currentView);
            }
            else
            {
                ClearButton(nextButton);
            }
        }
    }
    
    private void UpdateRightEntry(JournalView view)
    {
        if (view.rightEntry != null)
        {
            rightView.ShowEntry(view.rightEntry);
        }
    }

    private void ClearButton(Button button)
    {
        button.onClick.RemoveAllListeners();
        button.gameObject.SetActive(false);
    }

    private void SetButton(Button button, UnityAction onClickAction)
    {
        button.gameObject.SetActive(true);
        button.onClick.RemoveAllListeners(); 
        button.onClick.AddListener(onClickAction);
    }
    
    private void NextPage()
    {
        currentPageIndex++;
        UpdateViews();
    }

    private void PreviousPage()
    {
        currentPageIndex--;
        UpdateViews();
    }
    
    public void GoToSection(string sectionName)
    {
        int targetIndex = views.FindIndex(x => x.heading == sectionName);
        if (targetIndex != -1)
        {
            currentPageIndex = targetIndex;
            UpdateViews();
        }
    }
    
    
    
}

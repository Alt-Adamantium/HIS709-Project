using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Journal.Views
{
    public class RightViewHandler : ViewHandler
    {

        [SerializeField] private GameObject tableOfContents;
        [SerializeField] private Button characterSectionButton;
        [SerializeField] private Button eventSectionButton;
        [SerializeField] private Button conceptSectionButton;
        [SerializeField] private TMP_Text headerText;

        public override void ShowEntry(JournalEntry entry)
        {
            base.ShowEntry(entry);
            headerText.SetText(entry.entry_type.ToString());            
        }

        protected override void Start()
        {
            base.Start();
            base.ClearViews();
            
            ViewManager viewManager = GetComponentInParent<ViewManager>();

            characterSectionButton.onClick.AddListener(() =>
                {
                    viewManager.GoToSection("Characters");
                }
            );

            eventSectionButton.onClick.AddListener(() =>
                {
                    viewManager.GoToSection("Events");
                }
            );

            conceptSectionButton.onClick.AddListener(() =>
                {
                    viewManager.GoToSection("Concepts");
                }
            );

        }
        
        public void ShowTableOfContents()
        {
            Debug.Log("Show TOC");
            base.ClearViews();
            headerText.SetText("Table of Contents");
            tableOfContents.SetActive(true);
        }

        private void HideTableOfContents()
        {
            Debug.Log("Hide TOC");
            tableOfContents.SetActive(false);
        }

        public override void ClearViews()
        {
            base.ClearViews();
            HideTableOfContents();
        }
        
    }
}
using TMPro;
using UnityEngine;

namespace Journal.Views
{
    public class LeftViewHandler : ViewHandler
    {
        [SerializeField] private GameObject playerProfile;
        [SerializeField] private GameObject sectionHeading;
        [SerializeField] private TMP_Text sectionHeadingText;

        protected override void Start()
        {
            base.Start();
            base.ClearViews();
            playerProfile.SetActive(true);
        }
        
        public void ShowPlayerProfile()
        {
            base.ClearViews();
            HideSectionHeading();
            playerProfile.SetActive(true);
        }

        private void HidePlayerProfile()
        {
            playerProfile.SetActive(false);
        }
        
        public void ShowSectionHeading(string headingText)
        {
            base.ClearViews();
            HidePlayerProfile();
            sectionHeadingText.SetText(headingText);
            sectionHeading.SetActive(true);
        }

        private void HideSectionHeading()
        {
            sectionHeading.SetActive(false);
            sectionHeadingText.SetText("");
        }

        public override void ClearViews()
        {
            base.ClearViews();
            HidePlayerProfile();
            HideSectionHeading();
        }
        
        
    }
}
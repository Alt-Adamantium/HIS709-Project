using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DialogueCharacterProfile : MonoBehaviour
{
    
    public Image characterImage;
    public TMP_Text characterName;

    public void UpdateProfile(string text, string imageSource)
    {
        characterImage.sprite = Resources.Load<Sprite>(imageSource);
        characterName.SetText(text);
    }
    
}

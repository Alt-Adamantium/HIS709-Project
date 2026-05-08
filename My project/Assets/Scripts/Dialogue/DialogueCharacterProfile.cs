using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DialogueCharacterProfile : MonoBehaviour
{
    
    public Image characterImage;
    public TMP_Text characterName;

    public void UpdateProfile(string name, string imageSource)
    {
        characterImage.sprite = Resources.Load<Sprite>(imageSource);
        characterName.SetText(name);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

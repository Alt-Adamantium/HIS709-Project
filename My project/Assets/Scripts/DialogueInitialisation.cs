using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "DialogueInitialisation", menuName = "Scriptable Objects/DialogueInitialisation")]
public class DialogueInitialisation : ScriptableObject
{
    [SerializeField] private string dialogueID = "scene01_001";
    
    public string DialogueId  => dialogueID;
    
}

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ResponseHandler
{
    
    public GameObject gameObject;
    public Button button;
    public TMP_Text buttonText;

    public ResponseHandler(GameObject gameObject, Button button, TMP_Text buttonText)
    {
        this.gameObject = gameObject;
        this.button = button;
        this.buttonText = buttonText;
    }

    public void Clear()
    {
        button.onClick.RemoveAllListeners();
        buttonText.SetText("");
        gameObject.SetActive(false);
    }

    public void SetUp(string response, UnityAction onclickAction)
    {
        button.onClick.RemoveAllListeners();
        buttonText.SetText(response);
        button.onClick.AddListener(onclickAction);
        gameObject.SetActive(true);
    }
    
    public void SetUp(UnityAction onclickAction)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(onclickAction);
        gameObject.SetActive(true);
    }
    
    
}

public class DialogueResponse : MonoBehaviour
{

    public GameObject[] responses;
    private ResponseHandler[] responseHandlers;
    public ResponseHandler[] ResponseHandlers => responseHandlers;

    public GameObject responseContainer;    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        responseHandlers = new ResponseHandler[responses.Length];
        for (int i = 0; i < responses.Length; i++)
        {
            var text = responses[i].GetComponentInChildren<TMP_Text>();
            var button = responses[i].GetComponent<Button>();
            responseHandlers[i] = new ResponseHandler(responses[i], button, text);
            responseHandlers[i].Clear();
        }
    }

    public void ShowResponseContainer()
    {
        responseContainer.SetActive(true);
    }
    
    public void Clear()
    {
        responseContainer.SetActive(false);
        foreach (var responseHandler in responseHandlers)
        {
            responseHandler.Clear();
        }
    }

}

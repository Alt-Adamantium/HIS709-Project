using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SceneManager : MonoBehaviour
{
    [SerializeField] SceneTransitionHandler sceneTransitionHandler;
    
    [SerializeField] Image sceneBackground;
    
    private const string SCENE_DATA_PATH = "Config/scenes.yaml";
    private List<Scene> sceneData;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        sceneData = YamlUtils.LoadDatabase<SceneData>(SCENE_DATA_PATH).scenes;
    }

    public List<Scene> GetSceneData()
    {
        return sceneData;
    }

    public Scene GetScene(string id)
    {
        return sceneData.Find(x => x.id == id);
    }

    public void UpdateSceneBackground(string sourceImg)
    {
        sceneBackground.sprite = Resources.Load<Sprite>(sourceImg);
    }
    
    public void TransitionToScene(string id)
    {
        Scene scene = sceneData.Find(x => x.id == id);
        scene.event_triggers.ForEach(trigger => GameManager.Instance.OnGameEventTriggered(trigger));
    }

    public void TransitionToScene(TransitionData transitionData)
    {
        sceneTransitionHandler.PlayTransition(transitionData);
    }
}

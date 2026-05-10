using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using Object = UnityEngine.Object;


public class YamlUtils
{

    private class CoroutineRunner: MonoBehaviour { }
    
    private static IDeserializer deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance) 
        .Build();

    private static void LoadDataWebGL(string path, UnityAction<string> onComplete = null)
    {
        CoroutineRunner runner = new GameObject("YamlWebGL").AddComponent<CoroutineRunner>();
        runner.StartCoroutine(YamlWebRequest(path, runner, onComplete));
    }

    public static T LoadDatabase<T>(string path)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, path);

        string data = "";
        switch (Application.platform)
        {
            case (RuntimePlatform.WebGLPlayer):

                void OnComplete(string s)
                {
                    data = s;
                }
                LoadDataWebGL(filePath, OnComplete);
                break;
            case (RuntimePlatform.WindowsEditor):
                data = File.ReadAllText(filePath);
                break;
            default:
                data = File.ReadAllText(filePath);
                break;
        }
        
        
        return deserializer.Deserialize<T>(data);
    }
    
    public static IEnumerator LoadDatabase(string path, Type dataType, UnityAction<object> onComplete)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, path);

        string data = "";
        switch (Application.platform)
        {
            case (RuntimePlatform.WebGLPlayer):

                void OnComplete(string s)
                {
                    data = s;
                }
                yield return YamlWebRequest(filePath, OnComplete);
                break;
            case (RuntimePlatform.WindowsEditor):
                data = File.ReadAllText(filePath);
                break;
            default:
                data = File.ReadAllText(filePath);
                break;
        }
        onComplete?.Invoke(deserializer.Deserialize(data, dataType));
        // yield return deserializer.Deserialize(data, dataType);
    }
    
    private static IEnumerator YamlWebRequest(string fileName, CoroutineRunner runner, UnityAction<string> onComplete)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(fileName))
        {
            yield return request.SendWebRequest();

            if (request.result is UnityWebRequest.Result.ConnectionError or UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"Error loading YAML: {request.error}");
                onComplete?.Invoke(null);
            }
            else
            {
                string yamlContent = request.downloadHandler.text;
                Debug.Log("YAML successfully loaded: \n" + yamlContent);
                onComplete?.Invoke(yamlContent);
            }
        }
        
        Object.Destroy(runner.gameObject);
    }
    
    private static IEnumerator YamlWebRequest(string fileName, UnityAction<string> onComplete)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(fileName))
        {
            yield return request.SendWebRequest();

            if (request.result is UnityWebRequest.Result.ConnectionError or UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"Error loading YAML: {request.error}");
                onComplete?.Invoke(null);
            }
            else
            {
                string yamlContent = request.downloadHandler.text;
                Debug.Log("YAML successfully loaded: \n" + yamlContent);
                onComplete?.Invoke(yamlContent);
            }
        }
        
    }

    
}
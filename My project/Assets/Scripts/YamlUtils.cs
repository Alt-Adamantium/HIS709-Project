using System.IO;
using UnityEngine;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

public class YamlUtils
{
    public static T LoadDatabase<T>(string path)
    {
        T result = default;
        // Path.Combine handles the slashes correctly for different OS
        // string filePath = Path.Combine(Application.streamingAssetsPath, path);
        // string yamlContent = File.ReadAllText(filePath);
        TextAsset yaml = Resources.Load<TextAsset>(path);
        string yamlContent = yaml.text;

        // Configure the Deserializer to match your YAML naming (lowercase_with_underscores)
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance) 
            .Build();

        result = deserializer.Deserialize<T>(yamlContent);
        Debug.Log($"Versailles data from path {path} loaded successfully.");
        // if (File.Exists(filePath))
        // {
        //
        // }
        // else
        // {
        //     Debug.LogError($"YAML file not found at {filePath}");
        // }
        return result;
    }
}
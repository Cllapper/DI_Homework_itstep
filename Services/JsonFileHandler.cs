using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using DI_Homework.Abstractions;

namespace DI_Homework.Services;

public class JsonFileHandler<T> : IFileHandler<T>
{
    public string FormatName => "JSON";

    public void Save(IEnumerable<T> items, string filePath)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(items, options);
        File.WriteAllText(filePath, jsonString);
    }

    public IEnumerable<T> Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new List<T>();
        }
        string jsonString = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<IEnumerable<T>>(jsonString) ?? new List<T>();
    }
}
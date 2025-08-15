using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using DI_Homework.Abstractions;

namespace DI_Homework.Services;

public class XmlFileHandler<T> : IFileHandler<T>
{
    public string FormatName => "XML";

    public void Save(IEnumerable<T> items, string filePath)
    {
        var serializer = new XmlSerializer(typeof(List<T>));
        using var writer = new StreamWriter(filePath);
        serializer.Serialize(writer, new List<T>(items));
    }

    public IEnumerable<T> Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new List<T>();
        }
        var serializer = new XmlSerializer(typeof(List<T>));
        using var reader = new StreamReader(filePath);
        return (List<T>?)serializer.Deserialize(reader) ?? new List<T>();
    }
}
using System.Collections.Generic;

namespace DI_Homework.Abstractions;

public interface IFileHandler<T>
{
    void Save(IEnumerable<T> items, string filePath);
    IEnumerable<T> Load(string filePath);
    string FormatName { get; }
}
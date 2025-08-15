using System.IO;
using DI_Homework.Abstractions;

namespace DI_Homework.Services;

public class FileOutputWriter : IOutputWriter
{
    private readonly string _filePath;

    public FileOutputWriter(string filePath)
    {
        _filePath = filePath;
    }

    public void Write(string text)
    {
        File.AppendAllText(_filePath, text + Environment.NewLine);
    }
}
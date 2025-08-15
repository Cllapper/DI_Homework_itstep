using System;
using DI_Homework.Abstractions;

namespace DI_Homework.Services;

public class ConsoleOutputWriter : IOutputWriter
{
    public void Write(string text)
    {
        Console.WriteLine(text);
    }
}
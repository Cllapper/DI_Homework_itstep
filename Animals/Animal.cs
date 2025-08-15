using System.Text.Json.Serialization;
using System.Xml.Serialization;
using DI_Homework.Abstractions;

namespace DI_Homework.Animals;

[XmlInclude(typeof(Dog))]
[XmlInclude(typeof(Cat))]
[XmlInclude(typeof(Cow))]
[JsonDerivedType(typeof(Dog), typeDiscriminator: "dog")]
[JsonDerivedType(typeof(Cat), typeDiscriminator: "cat")]
[JsonDerivedType(typeof(Cow), typeDiscriminator: "cow")]
public abstract class Animal
{
    protected readonly IOutputWriter _writer;

    public string Name { get; set; }

    protected Animal(IOutputWriter writer, string name)
    {
        _writer = writer;
        Name = name;
    }

    public abstract string GetSound();

    public void DisplayName()
    {
        _writer.Write($"Це тварина: {Name}");
    }

    public void MakeSound()
    {
        _writer.Write($"{Name} каже: {GetSound()}");
    }
}
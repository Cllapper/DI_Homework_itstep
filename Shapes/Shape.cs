using System.Text.Json.Serialization;
using System.Xml.Serialization;
using DI_Homework.Abstractions;

namespace DI_Homework.Shapes;

[XmlInclude(typeof(Circle))]
[XmlInclude(typeof(Square))]
[JsonDerivedType(typeof(Circle), typeDiscriminator: "circle")]
[JsonDerivedType(typeof(Square), typeDiscriminator: "square")]
public abstract class Shape
{
    protected readonly IOutputWriter _writer;

    public string Name { get; set; }

    protected Shape(IOutputWriter writer, string name)
    {
        _writer = writer;
        Name = name;
    }

    public abstract string GetVisualRepresentation();

    public void DisplayName()
    {
        _writer.Write($"Це фігура: {Name}");
    }

    public void DisplayVisual()
    {
        _writer.Write(GetVisualRepresentation());
    }
}
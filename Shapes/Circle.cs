using DI_Homework.Abstractions;
namespace DI_Homework.Shapes;

public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle() : this(new Services.ConsoleOutputWriter(), "Default Circle", 1.0) { }
    public Circle(IOutputWriter writer, string name, double radius) : base(writer, name)
    {
        Radius = radius;
    }

    public override string GetVisualRepresentation() =>
        $"    ***\n  *     *\n *       *\n  *     *\n    ***\n(Радіус: {Radius})";
}
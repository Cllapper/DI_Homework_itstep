using DI_Homework.Abstractions;
namespace DI_Homework.Shapes;

public class Square : Shape
{
    public double Side { get; set; }

    public Square() : this(new Services.ConsoleOutputWriter(), "Default Square", 1.0) { }
    public Square(IOutputWriter writer, string name, double side) : base(writer, name)
    {
        Side = side;
    }

    public override string GetVisualRepresentation() =>
        $"*******\n*     *\n*     *\n*******\n(Сторона: {Side})";
}
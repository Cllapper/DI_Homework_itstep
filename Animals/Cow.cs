using DI_Homework.Abstractions;

namespace DI_Homework.Animals;

public class Cow : Animal
{
    public Cow() : this(new Services.ConsoleOutputWriter(), "Default Cow") { }
    public Cow(IOutputWriter writer, string name) : base(writer, name) { }
    public override string GetSound() => "Мууууу";
}
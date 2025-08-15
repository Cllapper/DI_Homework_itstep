using DI_Homework.Abstractions;

namespace DI_Homework.Animals;

public class Cat : Animal
{
    public Cat() : this(new Services.ConsoleOutputWriter(), "Default Cat") { }
    public Cat(IOutputWriter writer, string name) : base(writer, name) { }
    public override string GetSound() => "Мяу-мяу";
}
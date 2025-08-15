using DI_Homework.Abstractions;

namespace DI_Homework.Animals;

public class Dog : Animal
{
    public Dog() : this(new Services.ConsoleOutputWriter(), "Default Dog") { }
    public Dog(IOutputWriter writer, string name) : base(writer, name) { }
    public override string GetSound() => "Гав-гав";
}
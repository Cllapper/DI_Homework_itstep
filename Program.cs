using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using DI_Homework.Abstractions;
using DI_Homework.Animals;
using DI_Homework.Services;
using DI_Homework.Shapes;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        var serviceProvider = services.BuildServiceProvider();

        Console.WriteLine("--- Демонстрація Завдання 1 (Тварини) ---");
        DemonstrateTask1(serviceProvider);

        Console.WriteLine("\n--- Демонстрація Завдання 2 (Збереження/завантаження тварин) ---");
        DemonstrateTask2(serviceProvider);

        Console.WriteLine("\n--- Демонстрація Завдання 3 (Фігури) ---");
        DemonstrateTask3(serviceProvider);

        Console.WriteLine("\n--- Демонстрація Завдання 4 (Збереження/завантаження фігур) ---");
        DemonstrateTask4(serviceProvider);
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<IOutputWriter>(new FileOutputWriter("output.log"));
        services.AddTransient<JsonFileHandler<Animal>>();
        services.AddTransient<XmlFileHandler<Animal>>();
        services.AddTransient<JsonFileHandler<Shape>>();
        services.AddTransient<XmlFileHandler<Shape>>();
    }

    private static void DemonstrateTask1(IServiceProvider services)
    {
        var writer = services.GetRequiredService<IOutputWriter>();
        Console.WriteLine($"Результати будуть записані у {(writer is FileOutputWriter ? "файл output.log" : "консоль")}");

        var dog = new Dog(writer, "Рекс");
        var cat = new Cat(writer, "Мурчик");

        dog.DisplayName();
        dog.MakeSound();
        cat.DisplayName();
        cat.MakeSound();
    }

    private static void DemonstrateTask2(IServiceProvider services)
    {
        var writer = services.GetRequiredService<IOutputWriter>();

        var animals = new List<Animal>
        {
            new Dog(writer, "Дружок"),
            new Cat(writer, "Барсик"),
            new Cow(writer, "Зірка")
        };

        var jsonHandler = services.GetRequiredService<JsonFileHandler<Animal>>();
        string jsonFilePath = "animals.json";
        jsonHandler.Save(animals, jsonFilePath);
        Console.WriteLine($"Зберегли тварин у {jsonFilePath} у форматі {jsonHandler.FormatName}");

        var loadedAnimalsFromJson = jsonHandler.Load(jsonFilePath);
        Console.WriteLine($"Завантажено {loadedAnimalsFromJson.Count()} тварин з {jsonFilePath}:");
        foreach (var animal in loadedAnimalsFromJson)
        {
            Console.WriteLine($"- {animal.Name} ({animal.GetType().Name})");
        }

        var xmlHandler = services.GetRequiredService<XmlFileHandler<Animal>>();
        string xmlFilePath = "animals.xml";
        xmlHandler.Save(animals, xmlFilePath);
        Console.WriteLine($"\nЗберегли тварин у {xmlFilePath} у форматі {xmlHandler.FormatName}");

        var loadedAnimalsFromXml = xmlHandler.Load(xmlFilePath);
        Console.WriteLine($"Завантажено {loadedAnimalsFromXml.Count()} тварин з {xmlFilePath}:");
        foreach (var animal in loadedAnimalsFromXml)
        {
            Console.WriteLine($"- {animal.Name} ({animal.GetType().Name})");
        }
    }

    private static void DemonstrateTask3(IServiceProvider services)
    {
        var writer = services.GetRequiredService<IOutputWriter>();
        Console.WriteLine($"Результати будуть записані у {(writer is FileOutputWriter ? "файл output.log" : "консоль")}");

        var circle = new Circle(writer, "Велике коло", 5.0);
        var square = new Square(writer, "Малий квадрат", 2.0);

        circle.DisplayName();
        circle.DisplayVisual();
        square.DisplayName();
        square.DisplayVisual();
    }

    private static void DemonstrateTask4(IServiceProvider services)
    {
        var writer = services.GetRequiredService<IOutputWriter>();

        var shapes = new List<Shape>
        {
            new Circle(writer, "Коло 1", 3.0),
            new Square(writer, "Квадрат 1", 4.0),
            new Circle(writer, "Коло 2", 1.5)
        };

        var jsonHandler = services.GetRequiredService<JsonFileHandler<Shape>>();
        string jsonFilePath = "shapes.json";
        jsonHandler.Save(shapes, jsonFilePath);
        Console.WriteLine($"Зберегли фігури у {jsonFilePath} у форматі {jsonHandler.FormatName}");

        var loadedShapesFromJson = jsonHandler.Load(jsonFilePath);
        Console.WriteLine($"Завантажено {loadedShapesFromJson.Count()} фігур з {jsonFilePath}");

        var xmlHandler = services.GetRequiredService<XmlFileHandler<Shape>>();
        string xmlFilePath = "shapes.xml";
        xmlHandler.Save(shapes, xmlFilePath);
        Console.WriteLine($"\nЗберегли фігури у {xmlFilePath} у форматі {xmlHandler.FormatName}");

        var loadedShapesFromXml = xmlHandler.Load(xmlFilePath);
        Console.WriteLine($"Завантажено {loadedShapesFromXml.Count()} фігур з {xmlFilePath}");
    }
}
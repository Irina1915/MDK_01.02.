using System;

namespace MiniCSharpApp;

internal class Program
{
    private static void Main()
    {
        Console.Write("Как тебя зовут? ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            name = "друг";
        }

        Console.WriteLine($"Привет, {name}! Добро пожаловать в C#.");
    }
}

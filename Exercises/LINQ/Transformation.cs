using System;

namespace CsharpBasics.Exercises.LINQ;

public class Transformation
{
    public static void Run()
    {
        List<int> numbers = new() { 3, 5, 7, 9 };

        var result = numbers.Select(n => n * n);
        var text = numbers.Select(n => $"Value: {n}");
        foreach (int number in result)
        {
            Console.WriteLine(number);
        }
        foreach (string number in text)
        {
            Console.WriteLine(number);
        }
    }
}

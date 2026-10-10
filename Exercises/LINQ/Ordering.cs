using System;

namespace CsharpBasics.Exercises.LINQ;

public class Ordering
{
    public static void Run()
    {
        List<int> numbers = new() { 15, 2, 8, 21, 4, 10 };

        var result = numbers.OrderBy(n => n);
        var reverse = numbers.OrderByDescending(n => n);
        foreach (int number in result)
        {
            Console.WriteLine(number);
        }
        foreach (int number in reverse)
        {
            Console.WriteLine(number);
        }
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }

}


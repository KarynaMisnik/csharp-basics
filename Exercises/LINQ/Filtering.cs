using System;
using System.Globalization;

namespace CsharpBasics.Exercises.LINQ;

public class Filtering
{
    public static void Run()
    {
        List<int> numbers = new() { 3, 6, 17, 9, 11 };
        var result = numbers.Where(n => n < 10);
        var even = numbers.Where(n => n % 2 == 0);

        foreach (int number in result)
        {
            Console.WriteLine(number);
        }
        foreach (int number in even)
        {
            Console.WriteLine(number);
        }
    }
}


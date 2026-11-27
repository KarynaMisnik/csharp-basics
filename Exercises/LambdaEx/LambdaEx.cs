using System;

namespace CsharpBasics.Exercises.LambdaEx;

public class LambdaEx
{

    public static void Run()
    {
        Func<int, int, int> product = (a, b) => (a * b);
        Console.WriteLine(product(7, 7));

        Func<int, int> square = (a) => (a * a);
        Console.WriteLine(square(6));

        Action<string> text = word => Console.WriteLine($"This is my text: {word}");
        text("Hello, world");
        text("Hello, human");
    }

}

/*
Inside your Run() method, create three lambda expressions:
1. A Func that accepts two integers and returns their product.
2. A Func that accepts one integer and returns its square.
3. An Action that accepts a string and prints it.
*/
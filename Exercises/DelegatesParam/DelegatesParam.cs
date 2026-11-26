using System;

namespace CsharpBasics.Exercises.DelegatesParam;

public class DelegatesParam
{
    delegate void Operation(int num1, int num2);

    static void OperationSum(int num1, int num2)
    {
        Console.WriteLine("Sum: " + (num1 + num2));
    }

    static void OperationMultiply(int num1, int num2)
    {
        Console.WriteLine("Multiplication: " + num1 * num2);
    }

    public static void Run()
    {
        Operation operation = OperationSum;
        operation(3, 5);
        operation = OperationMultiply;
        operation(3, 5);
    }

}


/*
Try creating another delegate called Operation that:
- Returns void.
- Accepts two int parameters.
Create two matching methods:
- Add — prints the sum of two numbers.
- Multiply — prints the product of two numbers.
Use your delegate to execute both methods with numbers 5 and 3.
*/
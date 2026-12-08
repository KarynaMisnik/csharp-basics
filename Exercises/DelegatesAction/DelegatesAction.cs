using System;

namespace CsharpBasics.Exercises.DelegatesParam;

public class DelegatesAction
{


    public static void OperationSum(int num1, int num2)
    {
        Console.WriteLine("Sum: " + (num1 + num2));
    }

    public static void OperationMultiply(int num1, int num2)
    {
        Console.WriteLine("Multiplication: " + num1 * num2);
    }

    public static void Run()
    {
        Action<int, int> operation = OperationSum;
        Action<int, int> operation2 = OperationMultiply;

        operation(3, 5);
        operation2(3, 5);
    }

}



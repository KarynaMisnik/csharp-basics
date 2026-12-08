using System;

namespace CsharpBasics.Exercises.DelegatesParam;

public class DelegatesReturn
{
    delegate int Operation(int num1, int num2);

    static int OperationSum(int num1, int num2)
    {
        return num1 + num2;
    }

    static int OperationMultiply(int num1, int num2)
    {
        return num1 * num2;
    }

    public static void Run()
    {
        Operation operation = OperationSum;
        int sumResult = operation(3, 5);
        operation = OperationMultiply;
        int multiResult = operation(3, 5);
        Console.WriteLine(sumResult);
        Console.WriteLine(multiResult);
    }

}



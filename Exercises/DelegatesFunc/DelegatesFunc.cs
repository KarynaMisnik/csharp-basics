using System;

namespace CsharpBasics.Exercises.DelegatesParam;

public class DelegatesFunc
{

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
        Func<int, int, int> operation = OperationSum;
        Func<int, int, int> operation2 = OperationMultiply;

        int sumResult = operation(2, 6);
        int multiResult = operation2(2, 6);
        Console.WriteLine(sumResult);
        Console.WriteLine(multiResult);
    }

}



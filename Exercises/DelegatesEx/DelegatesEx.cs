using System;

namespace CsharpBasics.Exercises.DelegatesEx;

public class DelegatesEx
{
    delegate void Message();
    static void sayHello()
    {
        Console.WriteLine("Hello");
    }

    static void sayBye()
    {
        Console.WriteLine("Bye");
    }
    public static void Run()
    {
        Message message = sayHello; // no parantheses
        message();
        message = sayBye; // no parantheses
        message();
    }

}

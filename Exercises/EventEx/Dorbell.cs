using System;

namespace CsharpBasics.Exercises.EventEx;

public class Doorbell
{
   public event Action? Bell;
   public void Press()
   {
      Console.WriteLine("Ding Dong");
      Bell?.Invoke();
   }

   public static void Run()
   {
      Doorbell doorbell = new Doorbell();
      doorbell.Bell += () => Console.WriteLine("Someone is ringing");
      doorbell.Bell += () => Console.WriteLine("It is still ringing");
      doorbell.Press();
   }

}


/*
Create a class called Doorbell.

Requirements:
1. Declare an event called Pressed using Action.
2. Create a method called Press() that:
   - Prints "Doorbell pressed!".
   - Raises the event.
3. Inside your Run() method:
   - Create a Doorbell object.
   - Subscribe two lambda expressions to the event.
   - Call the Press() method.
   */
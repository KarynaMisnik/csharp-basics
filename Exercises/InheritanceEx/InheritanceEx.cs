using System;

namespace CsharpBasics.Exercises.InheritanceEx;

class Animal
{
    public string Name { get; set; } = "";
    public void Eat()
    {
        Console.WriteLine("Eating");
    }
}

class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("Woof");
    }
}

public class InheritanceEx
{
    public static void Run()
    {
        Dog dog = new Dog();

        dog.Name = "Max";
        dog.Eat();
        dog.Bark();
    }
}

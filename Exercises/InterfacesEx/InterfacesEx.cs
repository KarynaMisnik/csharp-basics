

interface IAnimal
{
    void MakeSound();
}

class Dog : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("Woof");
    }
}

class Cat : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("Meow");
    }
}

public class InterfacesEx
{
    public static void Run()
    {
        Dog dog = new Dog();
        Cat cat = new Cat();

        PlaySound(dog);
        PlaySound(cat);
    }
    static void PlaySound(IAnimal animal)
    {
        animal.MakeSound();
    }
}


using System;

namespace CsharpBasics.Exercises.CollectionsEx;

public class CollectionsEx
{
    public static void Run()
    {
        List<string> languages = ["C", "C#", "Java"];

        languages.Add("Kotlin");
        languages.Remove(languages[2]);

        foreach (string language in languages)
        {
            Console.WriteLine(language);
        }

        Dictionary<string, int> students = new()
{
    { "Anna", 4 },
    { "John", 3 },
    { "Max", 5 }
};

        students["Anna"] = 4;
        foreach (var student in students)
        {
            Console.WriteLine(student);
        }
    }
}


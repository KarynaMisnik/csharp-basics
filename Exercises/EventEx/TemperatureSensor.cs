using System;
using Microsoft.VisualBasic;

namespace CsharpBasics.Exercises.EventEx;

public class TemperatureSensor
{
    public event Action<string, int>? TemperatureChanged;
    public void UpdateTemperature(string city, int temp)
    {
        Console.WriteLine("Temperature updated!");
        TemperatureChanged?.Invoke(city, temp);
    }

    public static void Run()
    {
        TemperatureSensor sensor = new TemperatureSensor();
        sensor.TemperatureChanged += (city, temp) => Console.WriteLine($"Location: {city}, temperature:  {temp}");
        sensor.UpdateTemperature("Vaasa", -5);
    }
}


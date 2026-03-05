using System;

public class Person
{
    public int Id;
    public string Name;
    public int Age;

    public virtual void Display()
    {
        Console.WriteLine($"ID: {Id} | Name: {Name} | Age: {Age}");
    }
}
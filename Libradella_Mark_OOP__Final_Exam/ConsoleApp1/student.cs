using System;

public class Student : Person
{
    public string Course;
    public double Tuition;

    public override void Display()
    {
        Console.WriteLine($"[Student] ID: {Id} | Name: {Name} | Age: {Age} | Course: {Course} | Tuition: {Tuition}");
    }
}
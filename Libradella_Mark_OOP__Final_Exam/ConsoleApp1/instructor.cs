using System;

public class Instructor : Person
{
    public string Department;
    public double Salary;

    public override void Display()
    {
        Console.WriteLine($"[Instructor] ID: {Id} | Name: {Name} | Age: {Age} | Dept: {Department} | Salary: {Salary}");
    }
}
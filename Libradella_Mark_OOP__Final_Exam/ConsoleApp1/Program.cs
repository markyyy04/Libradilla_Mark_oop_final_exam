using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Person> people = new List<Person>();
        int choice;

        do
        {
            Console.Clear();
            Console.WriteLine("===== SCHOOL MANAGEMENT MENU =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Display All");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            Console.Clear();

            switch (choice)
            {
                case 1:
                    Student s = new Student();

                    Console.Write("Enter ID: ");
                    s.Id = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Name: ");
                    s.Name = Console.ReadLine();

                    Console.Write("Enter Age: ");
                    s.Age = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Course: ");
                    s.Course = Console.ReadLine();

                    Console.Write("Enter Tuition: ");
                    s.Tuition = Convert.ToDouble(Console.ReadLine());

                    people.Add(s);

                    Console.WriteLine("Student added successfully!");
                    Console.ReadKey();
                    break;

                case 2:
                    Instructor i = new Instructor();

                    Console.Write("Enter ID: ");
                    i.Id = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Name: ");
                    i.Name = Console.ReadLine();

                    Console.Write("Enter Age: ");
                    i.Age = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Department: ");
                    i.Department = Console.ReadLine();

                    Console.Write("Enter Salary: ");
                    i.Salary = Convert.ToDouble(Console.ReadLine());

                    people.Add(i);

                    Console.WriteLine("Instructor added successfully!");
                    Console.ReadKey();
                    break;

                case 3:
                    Console.WriteLine("===== LIST OF PEOPLE =====");

                    foreach (Person p in people)
                    {
                        p.Display();
                    }

                    Console.ReadKey();
                    break;

                case 4:
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    Console.ReadKey();
                    break;
            }

        } while (choice != 4);
    }
}
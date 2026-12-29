using System;

class Student
{
    public int StudentId;
    public string Name;
    public int Marks1, Marks2, Marks3;

    public int CalculateTotal()
    {
        return Marks1 + Marks2 + Marks3;
    }

    public double CalculateAverage()
    {
        return CalculateTotal() / 3.0;
    }

    public void DisplayDetails()
    {
        Console.WriteLine("Student ID: " + StudentId);
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Marks 1: " + Marks1);
        Console.WriteLine("Marks 2: " + Marks2);
        Console.WriteLine("Marks 3: " + Marks3);
        Console.WriteLine("Total: " + CalculateTotal());
        Console.WriteLine("Average: " + CalculateAverage());
        Console.WriteLine("------------------------");
    }
}


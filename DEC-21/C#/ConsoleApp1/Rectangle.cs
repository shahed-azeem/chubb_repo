
using System;

class Rectangle
{
    public double Length;
    public double Width;

    public double CalculateArea()
    {
        return Length * Width;
    }

    public double CalculatePerimeter()
    {
        return 2 * (Length + Width);
    }

    public void DisplayDetails()
    {
        Console.WriteLine("Length: " + Length);
        Console.WriteLine("Width: " + Width);
        Console.WriteLine("Area: " + CalculateArea());
        Console.WriteLine("Perimeter: " + CalculatePerimeter());
        Console.WriteLine("----------------------");
    }
}
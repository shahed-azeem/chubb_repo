using System;

class Vehicle
{
    public string RegistrationNumber;
    public string Brand;
    public string Model;
    public int Speed;

    public void Accelerate(int value)
    {
        Speed += value;
    }

    public void Brake(int value)
    {
        Speed -= value;

        if (Speed < 0)
        {
            Speed = 0;
        }
    }

    public void DisplayDetails()
    {
        Console.WriteLine("Registration Number: " + RegistrationNumber);
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Model: " + Model);
        Console.WriteLine("Speed: " + Speed + " km/h");
        Console.WriteLine("----------------------");
    }
}

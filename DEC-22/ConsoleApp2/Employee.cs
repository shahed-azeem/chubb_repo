class Employee
{
    // public int Id { get; set; }

    // public string Name { get; set; } = "";

    // public decimal Salary { get; set; }

    // public void DisplayDetails()
    // {
    //     Console.WriteLine($"ID: {Id}");
    //     Console.WriteLine($"Name: {Name}");
    //     Console.WriteLine($"Salary: {Salary}");
    // }

    public string Name{get;set;}

    public Employee(string name)
    {
        Name=name;
        Console.WriteLine("Employee Constructor "+Name);
    }


}
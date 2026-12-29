using ConsoleApp1;

public class Program
{
    public static void Main()
    {
        Employee emp= new Employee();
        Calculator cal=new Calculator();
        

        // emp.Id=1234;
        // emp.Name="Mani";
        // emp.Department="IT";
        // emp.Salary=90000;

        // Console.WriteLine(cal.add(2,3));
        // Console.WriteLine(cal.sub(2,3));
        // Console.WriteLine(cal.mul(2,3));
        // Console.WriteLine(cal.div(2,3));

        // Student s1 = new Student();
        // s1.StudentId = 101;
        // s1.Name = "Rahul";
        // s1.Marks1 = 85;
        // s1.Marks2 = 90;
        // s1.Marks3 = 80;

        // Student s2 = new Student();
        // s2.StudentId = 102;
        // s2.Name = "Priya";
        // s2.Marks1 = 95;
        // s2.Marks2 = 88;
        // s2.Marks3 = 92;

        // s1.DisplayDetails();
        // s2.DisplayDetails();

        // Rectangle r1 = new Rectangle();
        // r1.Length = 10;
        // r1.Width = 5;

        // Rectangle r2 = new Rectangle();
        // r2.Length = 8;
        // r2.Width = 4;

        // r1.DisplayDetails();
        // r2.DisplayDetails();


        // Vehicle v1 = new Vehicle();
        // v1.RegistrationNumber = "TS09AB1234";
        // v1.Brand = "Honda";
        // v1.Model = "City";
        // v1.Speed = 40;

        // Vehicle v2 = new Vehicle();
        // v2.RegistrationNumber = "TS10CD5678";
        // v2.Brand = "Hyundai";
        // v2.Model = "Creta";
        // v2.Speed = 60;

        // v1.Accelerate(30);
        // v1.Brake(20);

        // v2.Accelerate(50);
        // v2.Brake(150);

        // v1.DisplayDetails();
        // v2.DisplayDetails();


        Book b1 = new Book();
        b1.BookId = 101;
        b1.Title = "The Alchemist";
        b1.Author = "Paulo Coelho";
        b1.IsAvailable = true;

        Book b2 = new Book();
        b2.BookId = 102;
        b2.Title = "Atomic Habits";
        b2.Author = "James Clear";
        b2.IsAvailable = true;

        Book b3 = new Book();
        b3.BookId = 103;
        b3.Title = "Rich Dad Poor Dad";
        b3.Author = "Robert Kiyosaki";
        b3.IsAvailable = true;

        b1.BorrowBook();
        b2.BorrowBook();
        b2.ReturnBook();
        b3.BorrowBook();

        Console.WriteLine("\nBook Details:\n");

        b1.DisplayDetails();
        b2.DisplayDetails();
        b3.DisplayDetails();
    }
}

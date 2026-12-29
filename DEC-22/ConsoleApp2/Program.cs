using ConsoleApp2;

class Program
{
    public static void Main(string[] args)
    {
        // Employee emp1= new Employee();
        // emp1.Salary=50000;
        // Console.WriteLine(emp1.Salary);

        // Employee emp2= new Employee();
        // emp2.Salary=-10000;
        // Console.WriteLine(emp2.Salary);


        // Library lib=new Library();

        // Console.WriteLine(lib.AvailableBooks);

        // lib.AddBooks(20);

        // Console.WriteLine(lib.AvailableBooks);

        // lib.BorrowBooks(15);

        // Console.WriteLine(lib.AvailableBooks);

        // lib.BorrowBooks(100);

        // Console.WriteLine(lib.AvailableBooks);

        // Developer dev = new Developer();

        // dev.Id = 101;
        // dev.Name = "Rahul";
        // dev.Salary = 60000;
        // dev.ProgrammingLanguage = "C#";

        // dev.DisplayDetails();
        // dev.WriteCode();

        // Console.WriteLine();

        // Manager mgr = new Manager();

        // mgr.Id = 102;
        // mgr.Name = "Priya";
        // mgr.Salary = 90000;
        // mgr.TeamSize = 10;

        // mgr.DisplayDetails();
        // mgr.ManageTeam();

        // Developer dev=new Developer("Mani");
        // Console.WriteLine(dev.Name);

        // Calculator cal=new Calculator();

        // Console.WriteLine(cal.Add(2,5));

        // Console.WriteLine(cal.Add(2,5,7));

        // Console.WriteLine(cal.Add(2.5,5.7));

        INotification notification;

        notification=new EmailNotification();
        notification.Send("Welcome to the Application.");

        notification=new SmsNotification();
        notification.Send("Welcome to the Application.");

        notification=new WhatsAppNotification();
        notification.Send("Welcome to the Application.");
    }
}
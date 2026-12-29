using System;
using System.Collections.Generic;

internal class Program
{
    private static void Main()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("C# Collections Exercises");
            Console.WriteLine("1. Inventory Management");
            Console.WriteLine("2. Department Management");
            Console.WriteLine("3. Technical Support System");
            Console.WriteLine("4. Training Registration System");
            Console.WriteLine("0. Exit");
            Console.Write("Select an exercise: ");

            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                RunInventoryExercise();
            }
            else if (choice == "2")
            {
                RunDepartmentExercise();
            }
            else if (choice == "3")
            {
                RunTechnicalSupportExercise();
            }
            else if (choice == "4")
            {
                RunTrainingExercise();
            }
            else if (choice == "0")
            {
                return;
            }
            else
            {
                Console.WriteLine("Please enter a number from 0 to 4.");
            }
        }
    }

    private static void RunInventoryExercise()
    {
        InventoryManagementExercise inventory = new InventoryManagementExercise();
        inventory.Products.Add(new Product(101, "Laptop", 55000m, 10));
        inventory.Products.Add(new Product(102, "Mouse", 800m, 25));
        inventory.Products.Add(new Product(103, "Keyboard", 1500m, 15));
        inventory.Products.Add(new Product(104, "Monitor", 12000m, 3));
        inventory.Products.Add(new Product(105, "Webcam", 3000m, 2));

        Console.WriteLine("\n=== Exercise 1: Inventory Management ===");
        Console.WriteLine("\n1. Add a product:");
        inventory.AddProduct(new Product(106, "Headphones", 2500m, 8));
        inventory.AddProduct(new Product(101, "Duplicate Laptop", 100m, 1));

        Console.WriteLine("\n2. Search for product ID 103:");
        inventory.SearchProduct(103);

        Console.WriteLine("\n3. Update product ID 104 quantity to 4:");
        inventory.UpdateQuantity(104, 4);

        Console.WriteLine("\n4. Remove product ID 102:");
        inventory.DeleteProduct(102);

        Console.WriteLine("\n5. Products with quantity below 5:");
        inventory.DisplayLowStockProducts();

        Console.WriteLine("\n6. Total inventory value:");
        inventory.DisplayTotalInventoryValue();

        Console.WriteLine("\n7. Most expensive product:");
        inventory.DisplayMostExpensiveProduct();
    }

    private static void RunDepartmentExercise()
    {
        DepartmentManagementExercise departments = new DepartmentManagementExercise();
        departments.Departments.Add("IT", new List<Employee>());
        departments.Departments["IT"].Add(new Employee(201, "Rahul", "Developer"));
        departments.Departments["IT"].Add(new Employee(202, "Priya", "Developer"));
        departments.Departments["IT"].Add(new Employee(203, "Arjun", "Support Engineer"));

        departments.Departments.Add("HR", new List<Employee>());
        departments.Departments["HR"].Add(new Employee(204, "Sneha", "Recruiter"));
        departments.Departments["HR"].Add(new Employee(205, "Kiran", "HR Associate"));

        departments.Departments.Add("Operations", new List<Employee>());
        departments.Departments["Operations"].Add(new Employee(206, "Amit", "Coordinator"));
        departments.Departments["Operations"].Add(new Employee(207, "Neha", "Analyst"));

        Console.WriteLine("\n=== Exercise 2: Department Management ===");
        Console.WriteLine("\n1. Add a new department:");
        departments.AddDepartment("Finance");

        Console.WriteLine("\n2. Add an employee to an existing department:");
        departments.AddEmployee("Operations", new Employee(208, "Vikram", "Coordinator"));

        Console.WriteLine("\n3. Search across all departments for employee ID 202:");
        departments.SearchEmployee(202);

        Console.WriteLine("\n4. Transfer Rahul (ID 201) from IT to HR:");
        departments.TransferEmployee(201, "IT", "HR");

        Console.WriteLine("\n5. Employee count by department:");
        departments.DisplayDepartmentCounts();

        Console.WriteLine("\n6. Department(s) with the highest employee count:");
        departments.DisplayDepartmentWithMostEmployees();

        Console.WriteLine("\n7. Total employees across all departments:");
        departments.DisplayTotalEmployeeCount();
    }

    private static void RunTechnicalSupportExercise()
    {
        TechnicalSupportExercise support = new TechnicalSupportExercise();
        support.PendingTickets.Enqueue(new Ticket(101, "Password reset", "Pending"));
        support.PendingTickets.Enqueue(new Ticket(102, "Network issue", "Pending"));
        support.PendingTickets.Enqueue(new Ticket(103, "Software installation", "Pending"));
        support.PendingTickets.Enqueue(new Ticket(104, "Printer issue", "Pending"));
        support.PendingTickets.Enqueue(new Ticket(105, "Email configuration", "Pending"));

        Console.WriteLine("\n=== Exercise 3: Technical Support System ===");
        Console.WriteLine("\n1. Add a new ticket:");
        support.AddTicket(new Ticket(106, "VPN access", "Pending"));
        support.AddTicket(new Ticket(101, "Duplicate ticket", "Pending"));

        Console.WriteLine("\n2-4. Process the next two tickets in FIFO order:");
        support.ProcessNextTicket();
        support.ProcessNextTicket();

        Console.WriteLine("\n5. All pending tickets:");
        support.DisplayPendingTickets();

        Console.WriteLine("\n6. Most recently resolved ticket:");
        support.DisplayMostRecentlyResolvedTicket();

        Console.WriteLine("\n7. Reopen the most recently resolved ticket:");
        support.ReopenMostRecentlyResolvedTicket();

        Console.WriteLine("\n8. Pending and resolved ticket counts:");
        support.DisplayTicketCounts();
    }

    private static void RunTrainingExercise()
    {
        TrainingRegistrationExercise training = new TrainingRegistrationExercise();
        training.Courses.Add("C#", new HashSet<string>());
        training.Courses["C#"].Add("Rahul");
        training.Courses["C#"].Add("Priya");
        training.Courses["C#"].Add("Amit");

        training.Courses.Add("Angular", new HashSet<string>());
        training.Courses["Angular"].Add("Priya");
        training.Courses["Angular"].Add("Sneha");
        training.Courses["Angular"].Add("Rahul");

        training.Courses.Add("SQL", new HashSet<string>());
        training.Courses["SQL"].Add("Amit");
        training.Courses["SQL"].Add("Kiran");
        training.Courses["SQL"].Add("Sneha");

        Console.WriteLine("\n=== Exercise 4: Training Registration System ===");
        Console.WriteLine("\n1-2. Register a participant and prevent duplicate registration:");
        training.RegisterParticipant("C#", "Sneha");
        training.RegisterParticipant("C#", "Sneha");

        Console.WriteLine("\n3. Remove a participant from a course:");
        training.RemoveParticipant("SQL", "Amit");

        Console.WriteLine("\n4. All unique participants across the courses:");
        training.DisplayUniqueParticipants();

        Console.WriteLine("\n5. Participants attending both C# and Angular:");
        training.DisplayParticipantsInBothCourses("C#", "Angular");

        Console.WriteLine("\n6. Participants attending all three courses:");
        training.DisplayParticipantsInAllThreeCourses("C#", "Angular", "SQL");

        Console.WriteLine("\n7. Course-wise participant count:");
        training.DisplayCourseParticipantCounts();

        Console.WriteLine("\n8. Total number of unique participants:");
        training.DisplayUniqueParticipantCount();
    }
}

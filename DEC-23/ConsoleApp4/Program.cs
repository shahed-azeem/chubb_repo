// -------DELEGATE-------

// class Program
// {
//     public delegate int Operation(int a,int b);

//     public static int Add(int a,int b)
//     {
//         return a+b;
//     }

//     public static int Multiply(int a,int b)
//     {
//         return a*b;
//     }

//     public static void Main()
//     {
//         Operation op=Add;
//         Console.WriteLine(op(10,20));

//         op=;
//         Console.WriteLine(op(10,20));
//     }
// }

// using System;

// class Program
// {
//     public delegate double DeliveryCharge(double distance);

//     public static double StandardDelivery(double distance)
//     {
//         return distance * 10;
//     }

//     public static double ExpressDelivery(double distance)
//     {
//         return distance * 20;
//     }

//     public static void ProcessDelivery(double distance, DeliveryCharge calculate)
//     {
//         double charge = calculate(distance);

//         Console.WriteLine("Delivery charge: " + charge);
//     }

//     public static void Main(string[] args)
//     {
//         ProcessDelivery(15, StandardDelivery);

//         ProcessDelivery(15, ExpressDelivery);
//     }
// }



// using System;

// class OrderService
// {
//     public delegate void OrderHandler(string orderId);

//     public event OrderHandler? OrderPlaced;

//     public void PlaceOrder(string orderId)
//     {
//         Console.WriteLine("Order placed: " + orderId);

//         OrderPlaced?.Invoke(orderId);
//     }
// }

// class Program
// {
//     public static void SendEmail(string orderId)
//     {
//         Console.WriteLine("Email sent for: " + orderId);
//     }

//     public static void SendSMS(string orderId)
//     {
//         Console.WriteLine("SMS sent for: " + orderId);
//     }

//     public static void NotifyWarehouse(string orderId)
//     {
//         Console.WriteLine("Warehouse notified: " + orderId);
//     }

//     public static void Main(string[] args)
//     {
//         OrderService service = new OrderService();

//         // Subscribe to the event
//         service.OrderPlaced += SendEmail;
//         service.OrderPlaced += SendSMS;
//         service.OrderPlaced += NotifyWarehouse;

//         service.PlaceOrder("ORD101");

//         // Unsubscribe from the event
//         service.OrderPlaced -= SendSMS;

//         Console.WriteLine();

//         service.PlaceOrder("ORD102");
//     }
// }

// --------Lamda Expressions--------

// using System;

// class Program
// {
//     public delegate int Operation(int a, int b);

//     public static void Main(string[] args)
//     {
//         Operation add = (a, b) => a + b; // Lambda Expression

//         Operation subtract = (a, b) => a - b;

//         Operation multiply = (a, b) => a * b;

//         Operation calculate = (a, b) =>
//         {
//             int res=a+b;
//             Console.WriteLine("Calaculating...");
//             return res;
//         };

//         Console.WriteLine("Addition: " + add(20, 10));

//         Console.WriteLine("Subtraction: " + subtract(20, 10));

//         Console.WriteLine("Multiplication: " + multiply(20, 10));

//         Console.WriteLine(calculate(10,20));
//     }
// }

// using System;
// using System.Collections.Generic;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         List<int> numbers = new List<int>()
//         {
//             10, 15, 20, 25, 30, 35, 40
//         };

//         // Find the first number greater than 25
//         int result = numbers.Find(n => n > 25);

//         Console.WriteLine("First match: " + result);

//         // Find all even numbers
//         List<int> even = numbers.FindAll(n => n % 2 == 0);

//         Console.WriteLine("Even numbers: " + string.Join(", ", even));

//         // Check whether any number is greater than 35
//         bool exists = numbers.Exists(n => n > 35);

//         Console.WriteLine("Exists: " + exists);

//         // Remove all numbers below 25
//         numbers.RemoveAll(n => n < 25);

//         Console.WriteLine("Remaining: " + string.Join(", ", numbers));
//     }
// }


//-------LINQ--------

// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         List<int> numbers = new List<int>()
//         {
//             40, 10, 30, 20, 50, 20, 60
//         };

//         // 1. Where - Filter elements -- Language Integrated Query -- LINQ
//         var filtered = numbers.Where(n => n > 30);
//         Console.WriteLine("Filtered: " + string.Join(", ", filtered));

//         // 2. Select - Transform elements
//         var squares = numbers.Select(n => n * n);
//         Console.WriteLine("Squares: " + string.Join(", ", squares));

//         // 3. OrderBy - Ascending order
//         var ascending = numbers.OrderBy(n => n);
//         Console.WriteLine("Ascending: " + string.Join(", ", ascending));

//         // 4. OrderByDescending - Descending order
//         var descending = numbers.OrderByDescending(n => n);
//         Console.WriteLine("Descending: " + string.Join(", ", descending));

//         // 5. Distinct - Remove duplicates from result
//         var unique = numbers.Distinct();
//         Console.WriteLine("Unique: " + string.Join(", ", unique));

//         // 6. Aggregate operations
//         Console.WriteLine("Count: " + numbers.Count());
//         Console.WriteLine("Sum: " + numbers.Sum());
//         Console.WriteLine("Average: " + numbers.Average());
//         Console.WriteLine("Maximum: " + numbers.Max());
//         Console.WriteLine("Minimum: " + numbers.Min());

//         // 7. First matching element
//         Console.WriteLine("First match: " + numbers.First(n => n > 25));

//         // 8. Last element
//         Console.WriteLine("Last: " + numbers.Last());

//         // 9. Any - Check if at least one element matches
//         Console.WriteLine("Any above 50: " + numbers.Any(n => n > 50));

//         // 10. All - Check if every element matches
//         Console.WriteLine("All above 0: " + numbers.All(n => n > 0));

//         // 11. Take - Retrieve first 3 elements
//         var firstThree = numbers.Take(3);
//         Console.WriteLine("Take: " + string.Join(", ", firstThree));

//         // 12. Skip - Skip first 3 elements
//         var remaining = numbers.Skip(3);
//         Console.WriteLine("Skip: " + string.Join(", ", remaining));

//         // 13. Combine multiple operations
//         var result = numbers
//             .Where(n => n > 20)
//             .OrderByDescending(n => n)
//             .Take(3);

//         Console.WriteLine("Combined: " + string.Join(", ", result));
//     }
// }

// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Employee
// {
//     public int Id { get; set; }
//     public string Name { get; set; } = "";
//     public string Department { get; set; } = "";
//     public decimal Salary { get; set; }
// }

// class Program
// {
//     public static void Main(string[] args)
//     {
//         List<Employee> employees = new List<Employee>()
//         {
//             new Employee { Id = 101, Name = "Rahul", Department = "IT", Salary = 60000 },
//             new Employee { Id = 102, Name = "Priya", Department = "HR", Salary = 45000 },
//             new Employee { Id = 103, Name = "Amit", Department = "IT", Salary = 80000 },
//             new Employee { Id = 104, Name = "Sneha", Department = "HR", Salary = 50000 },
//             new Employee { Id = 105, Name = "Kiran", Department = "Finance", Salary = 70000 }
//         };

//         // 1. Filtering
//         Console.WriteLine("IT Employees:");

//         var itEmployees = employees.Where(e => e.Department == "IT");

//         foreach (var emp in itEmployees)
//         {
//             Console.WriteLine(emp.Name);
//         }

//         // 2. Projection - Retrieve only names
//         var names = employees.Select(e => e.Name);

//         Console.WriteLine("Names: " + string.Join(", ", names));

//         // 3. Sorting
//         Console.WriteLine("Sorted by Salary:");

//         var sorted = employees.OrderByDescending(e => e.Salary);

//         foreach (var emp in sorted)
//         {
//             Console.WriteLine($"{emp.Name} - {emp.Salary}");
//         }

//         // 4. Aggregation
//         Console.WriteLine("Total Salary: " + employees.Sum(e => e.Salary));

//         Console.WriteLine("Average Salary: " + employees.Average(e => e.Salary));

//         Console.WriteLine("Maximum Salary: " + employees.Max(e => e.Salary));

//         // 5. Find a particular employee
//         var employee = employees.FirstOrDefault(e => e.Id == 103);

//         Console.WriteLine("Employee Found: " + employee?.Name);

//         // 6. Group by Department
//         var groups = employees.GroupBy(e => e.Department);

//         foreach (var group in groups)
//         {
//             Console.WriteLine("Department: " + group.Key);

//             foreach (var emp in group)
//             {
//                 Console.WriteLine(emp.Name);
//             }
//         }

//         // 7. Department-wise salary aggregation
//         foreach (var group in groups)
//         {
//             Console.WriteLine($"{group.Key} - {group.Sum(e => e.Salary)}");
//         }

//         // 8. Top 2 highest-paid employees
//         var top = employees
//             .OrderByDescending(e => e.Salary)
//             .Take(2);

//         foreach (var emp in top)
//         {
//             Console.WriteLine($"{emp.Name} - {emp.Salary}");
//         }
//     }
// }


///-----Joins------
/// 

using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DepartmentId { get; set; }
}

class Department
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
}

class Program
{
    public static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 101, Name = "Rahul", DepartmentId = 1 },
            new Employee { Id = 102, Name = "Priya", DepartmentId = 2 },
            new Employee { Id = 103, Name = "Amit", DepartmentId = 1 },
            new Employee { Id = 104, Name = "Sneha", DepartmentId = 3 },
            new Employee { Id = 105, Name = "Kiran", DepartmentId = 5 }
        };

        List<Department> departments = new List<Department>()
        {
            new Department { DepartmentId = 1, DepartmentName = "IT" },
            new Department { DepartmentId = 2, DepartmentName = "HR" },
            new Department { DepartmentId = 3, DepartmentName = "Finance" },
            new Department { DepartmentId = 4, DepartmentName = "Marketing" }
        };

        // var result = employees.Join(
        //     departments,
        //     e => e.DepartmentId,
        //     d => d.DepartmentId,
        //     (e, d) => new
        //     {
        //         e.Name,
        //         d.DepartmentName
        //     }
        // );

        var result=from e in employees
                    join d in departments
                    on e.DepartmentId equals d.DepartmentId
                    select new
                    {
                        e.Name,
                        d.DepartmentName
                    };

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Name} - {item.DepartmentName}");
        }
    }
}
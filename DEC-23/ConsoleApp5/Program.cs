using System;

// public static class NumberExtensions
// {
//     public static bool IsEven(this int number)
//     {
//         return number % 2 == 0;
//     }

//     public static int Square(this int number)
//     {
//         return number * number;
//     }

//     public static bool IsPositive(this int number)
//     {
//         return number > 0;
//     }
// }

// class Program
// {
//     public static void Main(string[] args)
//     {
//         // int number = 10;

//         // Console.WriteLine("Even: " + number.IsEven());

//         // Console.WriteLine("Square: " + number.Square());

//         // Console.WriteLine("Positive: " + number.IsPositive());

//         object[] values={100,10.5,true,"Mani"};

//         foreach(object value in values)
//         {
//             switch (value)
//             {
//                 case int number:
//                     Console.WriteLine($"Integer: {number}");
//                     break;
//                 case string name:
//                     Console.WriteLine($"String: {name}");
//                     break;
//                 case double amount:
//                     Console.WriteLine($"Double: {amount}");
//                     break;
//                 case bool status:
//                     Console.WriteLine($"Boolean: {status}");
//                     break;
//                 default:
//                     Console.WriteLine("Unknown type.");
//                     break;
                
//             }
//         }
//     }
// }


//---------Exception Handling-----------

// using System;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         try
//         {
//             Console.Write("Enter a number: ");

//             int number = int.Parse(Console.ReadLine()!);

//             int result = 100 / number;

//             Console.WriteLine("Result: " + result);
//         }
//         catch (FormatException)
//         {
//             Console.WriteLine("Please enter a valid integer");
//         }
//         catch (DivideByZeroException)
//         {
//             Console.WriteLine("Cannot divide by zero");
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine("Unexpected error: " + ex.Message);
//         }
//         finally
//         {
//             Console.WriteLine("Operation completed");
//         }
//     }
// }

// using System;

// class Program
// {
//     public static void RegisterStudent(int age)
//     {
//         if (age < 18)
//         {
//             throw new ArgumentException("Minimum age is 18");
//         }

//         Console.WriteLine("Registration successful");
//     }

//     public static void Main(string[] args)
//     {
//         try
//         {
//             RegisterStudent(15);
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine(ex.Message);
//         }

//         Console.WriteLine("Application continues");
//     }
// }

// using System;

// class InsufficientStockException : Exception
// {
//     public InsufficientStockException(string message)
//         : base(message)
//     {
//     }
// }

// class Program
// {
//     public static void PlaceOrder(int quantity)
//     {
//         int availableStock = 10;

//         if (quantity > availableStock)
//         {
//             throw new InsufficientStockException(
//                 "Requested quantity exceeds available stock");
//         }

//         Console.WriteLine("Order placed successfully");
//     }

//     public static void Main(string[] args)
//     {
//         try
//         {
//             PlaceOrder(5);   // Succeeds
//             PlaceOrder(15);  // Throws InsufficientStockException
//         }
//         catch (InsufficientStockException ex)
//         {
//             Console.WriteLine($"Order failed: {ex.Message}");
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine($"Unexpected error: {ex.Message}");
//         }
//     }
// }

using System;

class Program
{
    static void Main(string[] args)
    {
        ProdInventory inventory = new ProdInventory();

        inventory.Products.Add(new Product(101, "Laptop", "Electronics", 55000, 10));
        inventory.Products.Add(new Product(102, "Mouse", "Accessories", 800, 20));
        inventory.Products.Add(new Product(103, "Keyboard", "Accessories", 1500, 15));
        inventory.Products.Add(new Product(104, "Monitor", "Electronics", 12000, 5));
        inventory.Products.Add(new Product(105, "Webcam", "Accessories", 3000, 3));
        inventory.Products.Add(new Product(106, "Tablet", "Electronics", 25000, 8));

        var productNames=inventory.Products.Select(p=>p.Name);

        foreach(string name in productNames)
        {
            Console.WriteLine(name);
        }
        var sortByDec=inventory.Products.OrderByDescending(p=>p.Price);
        foreach (var product in sortByDec)
        {
            Console.WriteLine($"{product.Name} - {product.Price}");
        }

        var topThreeExpensive = inventory.Products
        .OrderByDescending(p => p.Price)
        .Take(3);

        foreach (var product in topThreeExpensive)
        {
            Console.WriteLine($"{product.Name} - {product.Price}");
        }

        decimal averagePrice = inventory.Products.Average(p => p.Price);

        Console.WriteLine($"Average price: {averagePrice}");

        decimal totalInventoryValue = inventory.Products
        .Sum(p => p.Price * p.Quantity);

        Console.WriteLine($"Total inventory value: {totalInventoryValue}");

    }
}
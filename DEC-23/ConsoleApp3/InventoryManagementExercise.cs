using System;
using System.Collections.Generic;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public Product(int id, string name, decimal price, int quantity)
    {
        Id = id;
        Name = name;
        Price = price;
        Quantity = quantity;
        Quantity = quantity;
    }
}

public class InventoryManagementExercise
{
    public List<Product> Products = new List<Product>();

    public void AddProduct(Product product)
    {
        if (product.Id <= 0 || product.Name == "" || product.Price < 0 || product.Quantity < 0)
        {
            Console.WriteLine("Product details are invalid; product was not added.");
            return;
        }

        foreach (Product currentProduct in Products)
        {
            if (currentProduct.Id == product.Id)
            {
                Console.WriteLine("Product ID " + product.Id + " already exists; product was not added.");
                return;
            }
        }

        Products.Add(product);
        Console.WriteLine("Added " + product.Name + " (ID " + product.Id + ").");
    }

    public void SearchProduct(int id)
    {
        foreach (Product product in Products)
        {
            if (product.Id == id)
            {
                DisplayProduct(product);
                return;
            }
        }

        Console.WriteLine("Product ID " + id + " was not found.");
    }

    public void UpdateQuantity(int id, int quantity)
    {
        foreach (Product product in Products)
        {
            if (product.Id == id)
            {
                if (quantity < 0)
                {
                    Console.WriteLine("Quantity cannot be negative.");
                    return;
                }

                product.Quantity = quantity;
                Console.WriteLine("Updated " + product.Name + " quantity to " + quantity + ".");
                return;
            }
        }

        Console.WriteLine("Product ID " + id + " was not found.");
    }

    public void DeleteProduct(int id)
    {
        for (int i = 0; i < Products.Count; i++)
        {
            if (Products[i].Id == id)
            {
                Console.WriteLine("Removed " + Products[i].Name + " (ID " + id + ").");
                Products.RemoveAt(i);
                return;
            }
        }

        Console.WriteLine("Product ID " + id + " was not found.");
    }

    public void DisplayLowStockProducts()
    {
        bool foundProduct = false;
        foreach (Product product in Products)
        {
            if (product.Quantity < 5)
            {
                DisplayProduct(product);
                foundProduct = true;
            }
        }

        if (foundProduct == false)
        {
            Console.WriteLine("No products have quantity below 5.");
        }
    }

    public void DisplayTotalInventoryValue()
    {
        decimal totalValue = 0;
        foreach (Product product in Products)
        {
            totalValue = totalValue + product.Price * product.Quantity;
        }

        Console.WriteLine(totalValue);
    }

    public void DisplayMostExpensiveProduct()
    {
        if (Products.Count == 0)
        {
            Console.WriteLine("The inventory is empty.");
            return;
        }

        Product mostExpensive = Products[0];
        foreach (Product product in Products)
        {
            if (product.Price > mostExpensive.Price)
            {
                mostExpensive = product;
            }
        }

        DisplayProduct(mostExpensive);
    }

    private void DisplayProduct(Product product)
    {
        Console.WriteLine("ID: " + product.Id + ", Name: " + product.Name +
            ", Price: " + product.Price + ", Quantity: " + product.Quantity);
    }
}

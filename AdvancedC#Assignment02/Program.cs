using System;
using System.Collections.Generic;
using System.Linq;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; } // Electronics, Clothing, Food, Books
    public double Price { get; set; }
    public int Stock { get; set; }
}

class Program
{
    static void Main()
    {
        List<Product> catalog = new()
        {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };

        // ===========================
        // Task 01 - Smart Product Search
        // ===========================

        Console.WriteLine("----- Electronics -----");
        var electronics = SearchProducts(catalog, p => p.Category == "Electronics");
        PrintProducts(electronics);

        Console.WriteLine("\n----- Under $50 -----");
        var under50 = SearchProducts(catalog, p => p.Price < 50);
        PrintProducts(under50);

        Console.WriteLine("\n----- In Stock -----");
        var inStock = SearchProducts(catalog, p => p.Stock > 0);
        PrintProducts(inStock);

        Console.WriteLine("\n----- Clothing Under $100 -----");
        var clothing = SearchProducts(catalog,
            p => p.Category == "Clothing" && p.Price < 100);
        PrintProducts(clothing);

        // ===========================
        // Task 03.1 - Print Reports
        // ===========================

        Console.WriteLine("\n----- Short Report -----");

        PrintReport(catalog,
            p => Console.WriteLine($"{p.Name} - ${p.Price}"));

        Console.WriteLine("\n----- Detailed Report -----");

        PrintReport(catalog,
            p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

        // ===========================
        // Task 03.2 - Transform Products
        // ===========================

        Console.WriteLine("\n----- Summary List -----");

        var summary = TransformProducts(catalog,
            p => $"{p.Name} (${p.Price})");

        foreach (var item in summary)
            Console.WriteLine(item);

        Console.WriteLine("\n----- Price Labels -----");

        var labels = TransformProducts(catalog,
            p => p.Price > 100 ? "Expensive!" : "Affordable");

        for (int i = 0; i < catalog.Count; i++)
        {
            Console.WriteLine($"{catalog[i].Name}: {labels[i]}");
        }
    }

    // ===========================
    // Task 01
    // ===========================

    static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new();

        foreach (var product in products)
        {
            if (filter(product))
            {
                result.Add(product);
            }
        }

        return result;
    }

    static void PrintProducts(List<Product> products)
    {
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - ${product.Price} (Stock: {product.Stock})");
        }
    }

    // ===========================
    // Task 03.1
    // ===========================

    static void PrintReport(List<Product> products, Action<Product> action)
    {
        foreach (var product in products)
        {
            action(product);
        }
    }

    // ===========================
    // Task 03.2
    // ===========================

    static List<TResult> TransformProducts<TResult>(
        List<Product> products,
        Func<Product, TResult> transformer)
    {
        List<TResult> result = new();

        foreach (var product in products)
        {
            result.Add(transformer(product));
        }

        return result;
    }
}
using System;
using System.Diagnostics;
using System.Collections.Concurrent;
using ShopSystem.Common;
using ShopSystem.Infrastructure;
using ShopSystem.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

Console.WriteLine(" LAB 3");


using (var context = new ShopSystemContext())
{

    context.Database.EnsureCreated();


    var repo = new GenericRepository<ElectronicModel>(context);
    var service = new DbShopService<ElectronicModel>(repo, context);


    var category = new CategoryModel { Id = Guid.NewGuid(), Name = "General Electronics" };
    context.Categories.Add(category);
    await context.SaveChangesAsync();

    int count = 1000;


    Console.WriteLine($"\nGenerating {count} objects in parallel...");
    Stopwatch sw = Stopwatch.StartNew();

    var tempBag = new ConcurrentBag<ElectronicModel>();

    Parallel.For(0, count, (i) =>
    {

        var item = new ElectronicModel
        {
            Id = Guid.NewGuid(),
            Title = $"Gadget {i}",
            Price = (decimal)(new Random().NextDouble() * 1000 + 10),
            Brand = "ParallelBrand",
            CategoryId = category.Id,
            WarrantyMonths = 12
        };
        tempBag.Add(item);
    });

   
    foreach (var item in tempBag)
    {
        await service.CreateAsync(item);
    }
    await service.SaveAsync();

    sw.Stop();
    Console.WriteLine($"Created and saved to DB {count} items in {sw.ElapsedMilliseconds}ms");

  
    var allFromDb = await service.ReadAllAsync();
    var prices = allFromDb.Select(p => p.Price).ToList();

    if (prices.Any())
    {
        Console.WriteLine($"\nSTATISTICS (from SQLite):");
        Console.WriteLine($"Min Price: {prices.Min():C}");
        Console.WriteLine($"Max Price: {prices.Max():C}");
        Console.WriteLine($"Avg Price: {prices.Average():C}");
    }

    
    Console.WriteLine("\nPagination (Page 1, 5 items from DB):");
    var page = await service.ReadAllAsync(1, 5);
    foreach (var item in page)
    {
        Console.WriteLine($"[DB] {item.Title} - {item.Price:C}");
    }

    
    var jsonData = System.Text.Json.JsonSerializer.Serialize(allFromDb);
    await File.WriteAllTextAsync("db_export.json", jsonData);
    Console.WriteLine("\nAll data from DB exported to db_export.json");


}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
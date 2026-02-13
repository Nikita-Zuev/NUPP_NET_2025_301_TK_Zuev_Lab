using System.Diagnostics;
using ShopSystem.Common;

Console.WriteLine(" LAB 2: ASYNC & PARALLEL ");

var service = new AsyncShopService<Electronic>("products.json");
int count = 1000;


Console.WriteLine($"Generating {count} objects in parallel...");
Stopwatch sw = Stopwatch.StartNew();

Parallel.For(0, count, (i) =>
{
    var item = Electronic.CreateNew();

    service.CreateAsync(item).Wait();
});

sw.Stop();
Console.WriteLine($"Created {count} items in {sw.ElapsedMilliseconds}ms");


var all = await service.ReadAllAsync();
var prices = all.Select(p => p.Price).ToList();

decimal min = prices.Min();
decimal max = prices.Max();
decimal avg = prices.Average();

Console.WriteLine($"\nSTATISTICS:");
Console.WriteLine($"Min Price: {min:C}");
Console.WriteLine($"Max Price: {max:C}");
Console.WriteLine($"Avg Price: {avg:C}");


object syncLock = new object();
int counter = 0;
Parallel.For(0, 100, i => {
    lock (syncLock)
    {
        counter++;
    }
});
Console.WriteLine($"\nLock counter test: {counter} (expected 100)");


Console.WriteLine("\nPagination (Page 1, 5 items):");
var page = await service.ReadAllAsync(1, 5);
foreach (var item in page) Console.WriteLine(item.GetDescription());


await service.SaveAsync();
Console.WriteLine("\nData saved to products.json");

Console.WriteLine("Press any key to exit...");
Console.ReadKey();
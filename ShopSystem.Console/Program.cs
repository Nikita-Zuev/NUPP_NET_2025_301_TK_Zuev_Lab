using System;
using System.Linq;
using ShopSystem.Common;

Console.WriteLine("ONLINE STORE STARTUP");

var productService = new ShopService<BaseProduct>();


var phone = new Electronic("iPhone 15", 999.99m, "Apple", 12);
var book = new Book("Kingdom of the Cursed", 12.50m, "Kerri Maniscalco");


book.OnPriceChanged += (msg) => Console.WriteLine($" {msg}");

productService.Create(phone);
productService.Create(book);


Console.WriteLine("\n Available Products:");
foreach (var p in productService.ReadAll())
{
    Console.WriteLine(p.GetDescription());
}


Console.WriteLine("\n Updating book price...");
book.UpdatePrice(10.89m);


Console.WriteLine("\n Removing iPhone from inventory...");
productService.Remove(phone);


Console.WriteLine("\n Final Inventory:");
foreach (var p in productService.ReadAll())
{
    Console.WriteLine(p.GetDescription());
}

Console.WriteLine($"\nTotal products handled by system: {BaseProduct.TotalProductsCreated}");
Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
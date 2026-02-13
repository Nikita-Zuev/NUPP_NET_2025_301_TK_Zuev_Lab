using System;

namespace ShopSystem.Common
{
    public abstract class BaseProduct
    {
        public static int TotalProductsCreated; 
        public Guid Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }

        static BaseProduct() { TotalProductsCreated = 0; } 

        public BaseProduct(string title, decimal price)
        {
            Id = Guid.NewGuid();
            Title = title;
            Price = price;
            TotalProductsCreated++;
        }

        public virtual string GetDescription() => $"[ID: {Id}] {Title} - ${Price}";
    }
}
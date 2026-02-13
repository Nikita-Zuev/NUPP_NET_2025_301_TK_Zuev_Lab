using System;

namespace ShopSystem.Common
{
    public class Electronic : BaseProduct
    {
        public string Brand { get; set; }
        public int WarrantyMonths { get; set; }

        public Electronic(string title, decimal price, string brand, int warranty)
            : base(title, price)
        {
            Brand = brand;
            WarrantyMonths = warranty;
        }

        public override string GetDescription() =>
            base.GetDescription() + $" (Brand: {Brand}, Warranty: {WarrantyMonths}m)";

        
        private static readonly Random _rnd = new Random();
        private static readonly string[] _brands = { "Apple", "Samsung", "Sony", "Dell", "HP" };

        public static Electronic CreateNew()
        {
            return new Electronic(
                $"Gadget {_rnd.Next(1, 1000)}",
                (decimal)(_rnd.NextDouble() * 2000 + 10),
                _brands[_rnd.Next(_brands.Length)],
                _rnd.Next(6, 36)
            );
        }
    } 
} 
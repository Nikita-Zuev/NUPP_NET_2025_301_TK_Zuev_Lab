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
    }
}
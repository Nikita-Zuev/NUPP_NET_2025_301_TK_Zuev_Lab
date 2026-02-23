namespace ShopSystem.REST.Models
{
    public class ElectronicApiModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Brand { get; set; }
        public int WarrantyMonths { get; set; }
        public Guid CategoryId { get; set; }
    }
}
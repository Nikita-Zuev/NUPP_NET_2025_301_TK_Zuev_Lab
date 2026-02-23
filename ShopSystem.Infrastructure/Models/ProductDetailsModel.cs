namespace ShopSystem.Infrastructure.Models
{
   
    public class ProductDetailsModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public string ManufacturerCountry { get; set; }

        public Guid BaseProductModelId { get; set; }
        public BaseProductModel Product { get; set; }
    }
}
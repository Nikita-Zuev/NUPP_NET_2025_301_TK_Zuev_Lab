using System.Text.Json.Serialization;

namespace ShopSystem.Infrastructure.Models
{
    public class CategoryModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        [JsonIgnore] 
        public List<BaseProductModel> Products { get; set; } = new();
    }
}
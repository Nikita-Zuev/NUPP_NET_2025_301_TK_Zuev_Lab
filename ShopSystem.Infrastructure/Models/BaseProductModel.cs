using System.ComponentModel.DataAnnotations;

namespace ShopSystem.Infrastructure.Models
{
	public abstract class BaseProductModel
	{
		[Key]
		public Guid Id { get; set; }
		public string Title { get; set; }
		public decimal Price { get; set; }

		
		public Guid CategoryId { get; set; }
		public CategoryModel Category { get; set; }

		
		public ProductDetailsModel Details { get; set; }
	}
}
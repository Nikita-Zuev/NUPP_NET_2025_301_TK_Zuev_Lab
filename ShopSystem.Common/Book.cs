namespace ShopSystem.Common
{
    public delegate void PriceChangeHandler(string message); 

    public class Book : BaseProduct
    {
        public string Author { get; set; }
        public string ISBN { get; set; }

        public event PriceChangeHandler OnPriceChanged; 

        public Book(string title, decimal price, string author) : base(title, price)
        {
            Author = author;
        }

        public void UpdatePrice(decimal newPrice)
        {
            Price = newPrice;
            OnPriceChanged?.Invoke($"Book price '{Title}' has changed to ${newPrice}");
        }

        public override string GetDescription() =>
            base.GetDescription() + $" by {Author}";
    }
}
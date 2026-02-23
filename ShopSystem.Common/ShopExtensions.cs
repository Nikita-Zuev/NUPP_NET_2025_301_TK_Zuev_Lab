namespace ShopSystem.Common
{
    public static class ShopExtensions
    {
        public static string ToCurrencyFormat(this decimal amount) => $"USD {amount:N2}";
    }
}
namespace AutoMapperTest.Models.BankClientWrapper.Shared
{
    public class CurrencyBalanceWrapper
    {
        public decimal Balance { get; set; }
        public required string Currency { get; set; }
    }
}

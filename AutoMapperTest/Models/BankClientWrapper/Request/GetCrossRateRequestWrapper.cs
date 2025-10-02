namespace AutoMapperTest.Models.BankClientWrapper.Request
{
    public class GetCrossRateRequestWrapper
    {
        public required string SourceCurrency { get; set; }
        public required string DestCurrency { get; set; }
        public int UserId { get; set; }
    }
}

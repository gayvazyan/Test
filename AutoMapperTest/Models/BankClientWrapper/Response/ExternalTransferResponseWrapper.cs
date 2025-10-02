namespace AutoMapperTest.Models.BankClientWrapper.Response
{
    public class ExternalTransferResponseWrapper : BaseTransferResponseWrapper
    {
        public decimal Commission { get; set; }
        public string? CommissionCurrency { get; set; }
        public bool IsRealTime { get; set; }
    }
}

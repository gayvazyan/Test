namespace AutoMapperTest.Models.BankClientWrapper.Response
{
    public class InternationalTransferResponseWrapper : BaseTransferResponseWrapper
    {
        public decimal Commission { get; set; }
        public string? CommissionCurrency { get; set; }
    }
}

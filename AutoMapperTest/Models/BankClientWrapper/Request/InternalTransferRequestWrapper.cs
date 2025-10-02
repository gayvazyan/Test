using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Request
{
    public class InternalTransferRequestWrapper : ITransferCommissionOnlyRequestWrapper
    {
        public int UserId { get; set; }
        public Language Lang { get; set; }
        public int ClientId { get; set; }
        public long? RequestId { get; set; }
        public bool CommissionOnly { get; set; }
        public DateTime Date { get; set; }
        public string? ReceiverName { get; set; }
        public ProductType SourceProductType { get; set; }
        public ProductType DestinationProductType { get; set; }
        public required string SourceProductId { get; set; }
        public required string DestinationProductId { get; set; }
        public required string Purpose { get; set; }
        public decimal? WithdrawSum { get; set; }
        public string? WithdrawCurrencyISOCode { get; set; }
        public decimal? DepositSum { get; set; }
        public string? DepositCurrencyISOCode { get; set; }
        public bool IsRealTime { get; set; }
        public double? Rate { get; set; }
        public int? Repayment { get; set; }
        public int? PersKind { get; set; }
        public string? TaxCod { get; set; }
        public string? TaxId { get; set; }
        public bool IsForaPay { get; set; }
    }
}

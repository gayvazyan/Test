using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Request
{
    public class ExternalTransferRequestWrapper : ITransferCommissionOnlyRequestWrapper
    {
        public long? RequestId { get; set; }
        public int UserId { get; set; }
        public ProductType SourceProductType { get; set; }
        public required string SourceProductId { get; set; }
        public string? ReceiverName { get; set; }
        public string? ReceiverAccount { get; set; }
        public decimal Amount { get; set; }
        public required string SourceProductCurrency { get; set; }
        public required string Purpose { get; set; }
        public bool CommissionOnly { get; set; }
        public double? Rate { get; set; }
        public string? CommissionAccount { get; set; }
        public Language Lang { get; set; }
        public bool IsRealtime { get; set; }
    }
}

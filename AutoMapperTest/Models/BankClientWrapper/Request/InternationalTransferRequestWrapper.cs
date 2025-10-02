using AutoMapperTest.Models.BankClientWrapper.Enums;
using ProductType = AutoMapperTest.Models.BankClientWrapper.Enums.ProductType;

namespace AutoMapperTest.Models.BankClientWrapper.Request
{
    public class InternationalTransferRequestWrapper : ITransferCommissionOnlyRequestWrapper
    {
        public int UserId { get; set; }
        public Language Lang { get; set; }
        public DateTime? Date { get; set; }
        public decimal Amount { get; set; }
        public required string CurrencyCode { get; set; }
        public required string ReceiverBankSwift { get; set; }
        public required string ReceiverName { get; set; }
        public required string ReceiverBankName { get; set; }
        public required string ReceiverAccount { get; set; }
        public required string Purpose { get; set; }
        public ProductType SourceProductType { get; set; }
        public required string SourceProductId { get; set; }
        public string? MediatorBankSwift { get; set; }
        public bool CommissionOnly { get; set; }
        public required string Reason { get; set; }
        public required string TransferSphere { get; set; }
        public required string InfoForReciever { get; set; }
        public long? NDoc { get; set; }
        public required string CommissionAccount { get; set; }
        public string? MediatorBankAccount { get; set; }
        public long? RequestId { get; set; }
        public string? Rubvo { get; set; }
        public int? F59Pkind { get; set; }
        public string? PaymentPurposeCode { get; set; }
    }
}

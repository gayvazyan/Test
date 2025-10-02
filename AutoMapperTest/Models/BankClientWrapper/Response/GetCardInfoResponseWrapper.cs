using AutoMapperTest.Models.BankClientWrapper.Enums;
using AutoMapperTest.Models.BankClientWrapper.Shared;

namespace AutoMapperTest.Models.BankClientWrapper.Response
{
    public class GetCardInfoResponseWrapper
    {
        public DateTime AgreementDate { get; set; }
        public required string AgreementNumber { get; set; }
        public required string Description { get; set; }
        public required string Number { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public MainType MainType { get; set; }
        public CardType Type { get; set; }
        public required string EmbossedName { get; set; }
        public required string State { get; set; }
        public decimal HoldSum { get; set; }
        public decimal Limit { get; set; }
        public required string Currency { get; set; }
        public int OwnerId { get; set; }
        public required string AccountNumber { get; set; }
        public DateTime AccountOpenDate { get; set; }
        public CurrencyBalanceWrapper? CurrencyBalance { get; set; }
        public OverdraftCardInfoWrapper? OverdraftCardInfo { get; set; }
        public bool SendSms { get; set; }
        public bool SendEmail { get; set; }
        public int LimitCashCount { get; set; }
        public decimal LimitCashAmount { get; set; }
        public decimal ServiceAmount { get; set; }
        public string ServicePerKind { get; set; }
        public int CommissionGroup { get; set; }
        public string? AmdAccountNumber { get; set; }
        public string? UsdAccountNumber { get; set; }
        public string? RubAccountNumber { get; set; }
        public string? EurAccountNumber { get; set; }
        public required string ProfileName { get; set; }
        public int Profile { get; set; }
        public required string CommissionRate { get; set; }
        public int Color { get; set; }
    }
}

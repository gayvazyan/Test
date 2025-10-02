using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Shared
{
    public class ClientCardInfoWrapper
    {
        public required string Id { get; set; }
        public string? Description { get; set; }
        public string? CardRef { get; set; }
        public required string Number { get; set; }
        public required string Currency { get; set; }
        public required string State { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public MainType MainType { get; set; }
        public CardType Type { get; set; }
        public string? Contract { get; set; }
        public required string TypeName { get; set; }
        public decimal Limit { get; set; }
        public required string YearRate { get; set; }
        public string? ProfileName { get; set; }
        public string DayLimit { get; set; }
        public string? AccountName { get; set; }
        public required string Account { get; set; }
        public float? Offbal { get; set; }
        public int? Color { get; set; }
        public int Profile { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsDeliveried { get; set; }
        public CardStatusValue CardStatusValue { get; set; }
        public decimal Balance { get; set; }
        public string? HotStatus { get; set; }
        public int Corporation { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? DeliveryDuration { get; set; }
    }
}

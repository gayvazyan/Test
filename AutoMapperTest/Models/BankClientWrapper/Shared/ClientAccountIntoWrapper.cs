using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Shared
{
    public class ClientAccountIntoWrapper
    {
        public required string AccountId { get; set; }
        public required string AccountNumber { get; set; }
        public Dictionary<Language, string>? AccountType { get; set; }
        public AccountCategory AccountCategory { get; set; }
        public Dictionary<Language, string>? AccountCategoryName { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime CloseDate { get; set; }
        public decimal Balance { get; set; }
        public decimal MaxDebitAmount { get; set; }
        public bool CreditAllowed { get; set; }
        public bool DebitAllowed { get; set; }
        public Dictionary<Language, string>? State { get; set; }
        public bool IsOpen { get; set; }
        public bool IsLocked { get; set; }
        public required string CodeCurrency { get; set; }
        public DateTime LastTransactionDate { get; set; }
        public bool IsTransable { get; set; }
        public required string AccountName { get; set; }
        public required string CardId { get; set; }
        public required string Accesses { get; set; }
    }
}

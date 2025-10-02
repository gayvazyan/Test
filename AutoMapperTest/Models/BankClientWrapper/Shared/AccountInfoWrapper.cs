using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Shared
{
    public class AccountInfoWrapper
    {
        public required string AccountNumber { get; set; }
        public Dictionary<Language, string>? AccountTypeName { get; set; }
        public AccountCategory AccountCategory { get; set; }
        public Dictionary<Language, string>? AccountCategoryName { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }
        public bool CreditAllowed { get; set; }
        public bool DebitAllowed { get; set; }
        public Dictionary<Language, string>? StateName { get; set; }
        public bool IsOpen { get; set; }
        public bool IsLocked { get; set; }
        public  string CodeCurrency { get; set; }
        public DateTime LastTransactionDate { get; set; }
        public int ClientId { get; set; }
        public decimal Balance { get; set; }
        public decimal Equivalent { get; set; }
        public decimal MaxDebitAmount { get; set; }
        public decimal BalanceLimit { get; set; }
        public  string CardId { get; set; }
        public Dictionary<Language, string>? AccessName { get; set; }
        public AccessesType AccessId { get; set; }
        public AccountType AccountTypeId { get; set; }
        public double PurchaseRate { get; set; }
    }
}

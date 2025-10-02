namespace AutoMapperTest.Models.BankClientWrapper.Shared
{
    public class OverdraftCardInfoWrapper
    {
        public DateTime DebtBeginDate { get; set; }
        public decimal DebtLimit { get; set; }
        public decimal DebtAllowed { get; set; }
        public decimal OwnMeans { get; set; }
        public decimal CurrentDebt { get; set; }
        public decimal DebtInterest { get; set; }
        public decimal OverdueDebt { get; set; }
        public decimal OverduePenalty { get; set; }
        public decimal TechnicalOverdraftAmount { get; set; }
        public decimal TechnicalOverdraftPenalty { get; set; }
        public decimal TotalDebt { get; set; }
        public DateTime DebtCreationDate { get; set; }
        public double CurrentRate { get; set; }
        public int OverdueDaysCount { get; set; }
        public DateTime DebtPaymentDate { get; set; }
    }
}

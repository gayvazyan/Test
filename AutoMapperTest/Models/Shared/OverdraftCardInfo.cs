namespace AutoMapperTest.Models.Shared
{
    public class OverdraftCardInfo
    {
        public string DebtBeginDate { get; set; }
        public string DebtLimit { get; set; }
        public string DebtAllowed { get; set; }
        public string OwnMeans { get; set; }
        public string CurrentDebt { get; set; }
        public string DebtInterest { get; set; }
        public string OverdueDebt { get; set; }
        public string OverduePenalty { get; set; }
        public string TechnicalOverdraftAmount { get; set; }
        public string TechnicalOverdraftPenalty { get; set; }
        public string TotalDebt { get; set; }
        public string DebtCreationDate { get; set; }
        public string CurrentRate { get; set; }
        public string OverdueDaysCount { get; set; }
        public string DebtPaymentDate { get; set; }
    }
}

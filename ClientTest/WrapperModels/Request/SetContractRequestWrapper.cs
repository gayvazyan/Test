using ClientTest.Models;

namespace ClientTest.WrapperModels.Request
{
    public class SetContractRequestWrapper
    {
        public ProductType ProductType { get; set; }

        public string CustomerId { get; set; }

        public DateTime AgreementDate { get; set; }

        public string AgreementId { get; set; }

        public int ProductId { get; set; }

        public int LoanSource { get; set; }

        public int LoanDestination { get; set; }

        public int ContractType { get; set; }

        public int LineType { get; set; }

        public string Branch { get; set; }

        public string ReceiptAccount { get; set; }

        public string ReceiptCard { get; set; }

        public decimal ContractAmount { get; set; }

        public decimal ProvidingAmount { get; set; }

        public string Currency { get; set; }

        public double InterestRate { get; set; }

        public DateTime ContractStartDate { get; set; }

        public DateTime ContractEndDate { get; set; }

        public int PeriodKind { get; set; }

        public int PeriodCount { get; set; }

        public int Region { get; set; }

        public DateTime FirstPayDate { get; set; }

        public int Target { get; set; }

        public int AttractType { get; set; }

        public string Owner { get; set; }

        public int ProcessType { get; set; }

        public string Note { get; set; }

        public string Dispute { get; set; }
    }
}

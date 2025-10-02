namespace AutoMapperTest.Models.BankClientWrapper.Enums
{
    public enum CardStatusValue
    {
        RequestSentBank = 1,
        CardIssued,
        ValidateCard,
        ActiveCard,
        OfflineValidCard,
        OfflineCard,
        Undefined,
        TemporaryBlocked,
        Blocked,
        DoNotHonor
    }
}

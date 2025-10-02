namespace Console.Models.JSON
{
    public enum ErrorCode
    {
        Success = 10,
        WrongRequest = 99,
        GenericFailed = 111,
        MissingParameters = 112,
        IpIsBlocked = 124,
        AccountNotFound = 125,
        SessionNotFound = 126,
        AccountIsBlocked = 131,
        ProviderNotFound = 137,
        WrongHash = 139,
        CanNotBeNegative = 143,
        MustBeMoreThanZero = 144,
        CurrencyNotFound = 145,
        AccessDeniedForGivenProvider = 150,
        DuplicatedProvidersTransactionid = 151,
        TransactionLimitWasReached = 152,
        TransactionAmountAndLimitDontMatch = 153,
        IncorrectTransactionIdFormat = 155,
        AccountIsSuspended = 159,
        UnableToGetBalance = 170,
        PaymentAccountNotFound = 174,
        ProviderIsDisabled = 186,
        UserHasToAcceptRequiredTerms = 195
    }
}

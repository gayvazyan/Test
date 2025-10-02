namespace ConsoleAppEx.Enums
{
    [Flags]
    public enum TransactionStatus
    {
        Init = 0,
        Succeeded = 1,
        Registered = 2,
        PaySubmitted = 4,
        Refunded = 8,
        Deposited = 16,
        Cancelled = 32
    }
}

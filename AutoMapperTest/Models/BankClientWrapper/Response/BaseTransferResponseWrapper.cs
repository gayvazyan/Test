

using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Response
{
    public class BaseTransferResponseWrapper
    {
        public required string DocumentId { get; set; }
        public TransferStatus Status { get; set; }
        public long Ndoc { get; set; }
    }
}

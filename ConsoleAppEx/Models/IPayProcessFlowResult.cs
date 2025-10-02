using System.Diagnostics.CodeAnalysis;

namespace ConsoleAppEx.Models
{
    public class IPayProcessFlowResult
    {
        [MemberNotNullWhen(true, nameof(ThreeDSData))]
        public bool Is3DS { get; set; }

        public required string OrderId { get; set; }
        public string? RedirectUrl { get; set; }

        public ThreeDSData? ThreeDSData { get; set; }
    }

    public class ThreeDSData
    {
        public required string AscUrl { get; set; }
        public required string PaReq { get; set; }
        public required string CReq { get; set; }
        public required string TermUrl { get; set; }
    }
}

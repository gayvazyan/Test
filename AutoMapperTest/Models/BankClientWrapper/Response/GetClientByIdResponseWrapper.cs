using AutoMapperTest.Models.BankClientWrapper.Enums;
using AutoMapperTest.Models.BankClientWrapper.Shared;

namespace AutoMapperTest.Models.BankClientWrapper.Response
{
    public class GetClientByIdResponseWrapper
    {
        public int ClientId { get; set; }
        public Dictionary<Language, string> SurName { get; set; }
        public Dictionary<Language, string> FirstName { get; set; }
        public Dictionary<Language, string> PatrName { get; set; }
        public Gender Gender { get; set; }
        public DateTime BirthDay { get; set; }
        public Dictionary<Language, string> BirthPlace { get; set; }
        public string SocialCardNumber { get; set; }
        public Dictionary<Language, string> Citizenship { get; set; }
        public int Residental { get; set; }
        public string Email { get; set; }
        public string HomePhone { get; set; }
        public string JobPhone { get; set; }
        public string MobilePhone { get; set; }
        public Dictionary<Language, string> TariffPlan { get; set; }
        public Dictionary<Language, string> OfficeName { get; set; }
        public int Kind { get; set; }
        public string TaxPayer { get; set; }
        public List<LocationInfoWrapper> Locations { get; set; }
        public List<DocumentInfoWrapper> Documents { get; set; }
    }
}

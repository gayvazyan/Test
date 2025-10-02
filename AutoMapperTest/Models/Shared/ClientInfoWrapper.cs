using AutoMapperTest.Models.BankClientWrapper.Enums;
using AutoMapperTest.Models.BankClientWrapper.Shared;

namespace AutoMapperTest.Models.Shared
{
    public class ClientInfoWrapper
    {
        public int ClientId { get; set; }

        public Dictionary<Language, string> SurName { get; set; }

        public Dictionary<Language, string> FirstName { get; set; }

        public Dictionary<Language, string> PatrName { get; set; }

        public Gender Gender { get; set; }

        public string MaritalStatusCode { get; set; }

        public DateTime BirthDay { get; set; }

        public Dictionary<Language, string> BirthPlace { get; set; }

        public string SocialCardNumber { get; set; }

        public string Residental { get; set; }

        public string CitizenshipCountryCode { get; set; }

        public string ResidentalCountryCode { get; set; }

        public string BirthCountryCode { get; set; }

        public string Email { get; set; }

        public string MobileCountry { get; set; }

        public string MobileCountryCode { get; set; }

        public string MobilePhoneCode { get; set; }

        public string MobilePhoneNumber { get; set; }

        public string OtherCountry { get; set; }

        public string OtherCountryCode { get; set; }

        public string OtherPhoneCode { get; set; }

        public string OtherPhoneNumber { get; set; }

        public Dictionary<Language, string> TariffPlan { get; set; }

        public Dictionary<Language, string> OfficeName { get; set; }

        public int Kind { get; set; }

        public string TaxPayer { get; set; }

        public int IndustryCode { get; set; }

        public int EducationCode { get; set; }

        public bool IsBankEmployee { get; set; }

        public string BranchCode { get; set; }

        public string CardName { get; set; }

        public List<LocationInfoWrapper> Location { get; set; }

        public List<DocumentInfoWrapper> Document { get; set; }

        public int Vip { get; set; }

        public int Bankempl { get; set; }

        public int Bankrel { get; set; }

        public int Bankreltrn { get; set; }

        public string Cstkey { get; set; }

        public int State { get; set; }

        public string University { get; set; }

        public int FamilyMembers { get; set; }

        public DateTime OpenDate { get; set; }

        public string NextModif { get; set; }

        public string Position { get; set; }

        public string Workplace { get; set; }

        public Language Lang { get; set; }

        public string Incomevolume { get; set; }

        public string Incomesources { get; set; }

        public string Incomeinfo { get; set; }

        public string Services { get; set; }

        public string Serviceinfo { get; set; }

        public string AddrCoincide { get; set; }

        public string ProcCstData { get; set; }

        public string Kycstatus { get; set; }

    }
}

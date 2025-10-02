using AutoMapperTest.Models.Responses;
using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Shared
{
    public class ClientInfo : BaseResponse
    {
        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }

        [JsonPropertyName("surName")]
        public LangValueTranslations SurName { get; set; }

        [JsonPropertyName("firstName")]
        public LangValueTranslations FirstName { get; set; }

        [JsonPropertyName("patrName")]
        public LangValueTranslations PatrName { get; set; }

        [JsonPropertyName("sex")]
        public string Sex { get; set; }

        [JsonPropertyName("maritalStatusCode")]
        public string MaritalStatusCode { get; set; }

        [JsonPropertyName("birthDay")]
        public string BirthDay { get; set; }

        [JsonPropertyName("birthPlace")]
        public LangValueTranslations BirthPlace { get; set; }

        [JsonPropertyName("socialCardNumber")]
        public string SocialCardNumber { get; set; }

        [JsonPropertyName("residental")]
        public string Residental { get; set; }

        [JsonPropertyName("CitizenshipCountryCode")]
        public string CitizenshipCountryCode { get; set; }

        [JsonPropertyName("residentalCountryCode")]
        public string ResidentalCountryCode { get; set; }

        [JsonPropertyName("BirthCountryCode")]
        public string BirthCountryCode { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("mobileCountry")]
        public string MobileCountry { get; set; }

        [JsonPropertyName("mobileCountryCode")]
        public string MobileCountryCode { get; set; }

        [JsonPropertyName("MobilePhoneCode")]
        public string MobilePhoneCode { get; set; }

        [JsonPropertyName("MobilePhoneNumber")]
        public string MobilePhoneNumber { get; set; }

        [JsonPropertyName("otherCountry")]
        public string OtherCountry { get; set; }

        [JsonPropertyName("otherCountryCode")]
        public string OtherCountryCode { get; set; }

        [JsonPropertyName("OtherPhoneCode")]
        public string OtherPhoneCode { get; set; }

        [JsonPropertyName("OtherPhoneNumber")]
        public string OtherPhoneNumber { get; set; }

        [JsonPropertyName("tariffPlan")]
        public LangValueTranslations TariffPlan { get; set; }

        [JsonPropertyName("officeName")]
        public LangValueTranslations OfficeName { get; set; }

        [JsonPropertyName("kind")]
        public string Kind { get; set; }

        [JsonPropertyName("taxPayer")]
        public string TaxPayer { get; set; }

        [JsonPropertyName("industryCode")]
        public string IndustryCode { get; set; }

        [JsonPropertyName("educationCode")]
        public string EducationCode { get; set; }

        [JsonPropertyName("isBankEmployee")]
        public string IsBankEmployee { get; set; }

        [JsonPropertyName("branchCode")]
        public string BranchCode { get; set; }

        [JsonPropertyName("cardName")]
        public string CardName { get; set; }

        [JsonPropertyName("Location")]
        public List<LocationInfo> Location { get; set; }

        [JsonPropertyName("Document")]
        public List<DocumentInfo> Document { get; set; }

        [JsonPropertyName("vip")]
        public string Vip { get; set; }

        [JsonPropertyName("bankempl")]
        public string Bankempl { get; set; }

        [JsonPropertyName("bankrel")]
        public string Bankrel { get; set; }

        [JsonPropertyName("bankreltrn")]
        public string Bankreltrn { get; set; }

        [JsonPropertyName("cstkey")]
        public string Cstkey { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; }

        [JsonPropertyName("university")]
        public string University { get; set; }

        [JsonPropertyName("familyMembers")]
        public string FamilyMembers { get; set; }

        [JsonPropertyName("openDate")]
        public string OpenDate { get; set; }

        [JsonPropertyName("nextModif")]
        public string NextModif { get; set; }

        [JsonPropertyName("position")]
        public string Position { get; set; }

        [JsonPropertyName("workplace")]
        public string Workplace { get; set; }

        [JsonPropertyName("lang")]
        public string Lang { get; set; }

        [JsonPropertyName("incomevolume")]
        public string Incomevolume { get; set; }

        [JsonPropertyName("incomesources")]
        public string Incomesources { get; set; }

        [JsonPropertyName("incomeinfo")]
        public string Incomeinfo { get; set; }

        [JsonPropertyName("services")]
        public string Services { get; set; }

        [JsonPropertyName("serviceinfo")]
        public string Serviceinfo { get; set; }

        [JsonPropertyName("addrcoincide")]
        public string AddrCoincide { get; set; }

        [JsonPropertyName("procCstData")]
        public string ProcCstData { get; set; }

        [JsonPropertyName("kycstatus")]
        public string Kycstatus { get; set; }
    }
}

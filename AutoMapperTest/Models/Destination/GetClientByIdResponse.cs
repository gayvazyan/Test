using System.Text.Json.Serialization;
using AutoMapperTest.Models.Shared;

namespace AutoMapperTest.Models.Responses
{
    public class GetClientByIdResponse : BaseResponse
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

        [JsonPropertyName("birthDay")]
        public string BirthDay { get; set; }

        [JsonPropertyName("birthPlace")]
        public LangValueTranslations BirthPlace { get; set; }

        [JsonPropertyName("socialCardNumber")]
        public string SocialCardNumber { get; set; }

        [JsonPropertyName("citizenship")]
        public LangValueTranslations Citizenship { get; set; }

        [JsonPropertyName("residental")]
        public string Residental { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("homePhone")]
        public string HomePhone { get; set; }

        [JsonPropertyName("jobPhone")]
        public string JobPhone { get; set; }

        [JsonPropertyName("mobilePhone")]
        public string MobilePhone { get; set; }

        [JsonPropertyName("tariffPlan")]
        public LangValueTranslations TariffPlan { get; set; }

        [JsonPropertyName("officeName")]
        public LangValueTranslations OfficeName { get; set; }

        [JsonPropertyName("kind")]
        public string Kind { get; set; }

        [JsonPropertyName("taxPayer")]
        public string TaxPayer { get; set; }

        [JsonPropertyName("Location")]
        public List<LocationInfo> Location { get; set; }

        [JsonPropertyName("Document")]
        public List<DocumentInfo> Document { get; set; }
    }
}

using System.Text.Json;
using System.Text.Json.Serialization;

namespace EkengAdapter.Infrastructure.Models.Responses
{
    public class GetCitizenInfoBySsnResult
    {
        [JsonPropertyName("last_name")]
        public string LastName { get; set; }

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }

        [JsonPropertyName("SSN")]
        public string SSN { get; set; }

        [JsonPropertyName("passport_data")]
        public PassportData PassportData { get; set; }

        [JsonPropertyName("e_civil")]
        public string ECivil { get; set; }

        [JsonPropertyName("vehicle_info")]
        public string VehicleInfo { get; set; }

        [JsonPropertyName("driving_license")]
        public string DrivingLicense { get; set; }

        [JsonPropertyName("e_register")]
        public string ERegister { get; set; }

        [JsonPropertyName("ces_data")]
        public string CesData { get; set; }
    }

    public class PassportData
    {
        [JsonPropertyName("PNum")]
        public string PNum { get; set; }

        [JsonPropertyName("SSNIndicator")]
        public string SSNIndicator { get; set; }

        [JsonPropertyName("Photo")]
        public string Photo { get; set; }

        [JsonPropertyName("IsDead")]
        public string IsDead { get; set; }

        [JsonPropertyName("AVVDocuments")]
        public AVVDocuments AVVDocuments { get; set; }

        [JsonPropertyName("AVVRegistrationAddress")]
        public AVVRegistrationAddress AVVRegistrationAddress { get; set; }
    }

    public class AVVDocuments
    {
        [JsonPropertyName("AVVDocument")]
        [JsonConverter(typeof(SingleOrArrayConverter))]
        public List<AVVDocument> AVVDocument { get; set; }
    }

    public class AVVDocument
    {
        [JsonPropertyName("DocumentIdentifier")]
        public DocumentIdentifier DocumentIdentifier { get; set; }

        [JsonPropertyName("DocumentDepartment")]
        public string DocumentDepartment { get; set; }

        [JsonPropertyName("Citizenship")]
        public Citizenship Citizenship { get; set; }

        [JsonPropertyName("LastName")]
        public string LastName { get; set; }

        [JsonPropertyName("FirstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("MiddleName")]
        public string MiddleName { get; set; }

        [JsonPropertyName("EnglishLastName")]
        public string EnglishLastName { get; set; }

        [JsonPropertyName("EnglishFirstName")]
        public string EnglishFirstName { get; set; }

        [JsonPropertyName("EnglishMiddleName")]
        public string EnglishMiddleName { get; set; }

        [JsonPropertyName("BirthDate")]
        public string BirthDate { get; set; }

        [JsonPropertyName("Gender")]
        public string Gender { get; set; }

        [JsonPropertyName("IssuanceDate")]
        public string IssuanceDate { get; set; }

        [JsonPropertyName("ValidityDate")]
        public string ValidityDate { get; set; }
    }

    public class Citizenship
    {
        [JsonPropertyName("CountryName")]
        public string CountryName { get; set; }

        [JsonPropertyName("CountryCode")]
        public string CountryCode { get; set; }
    }

    public class DocumentIdentifier
    {
        [JsonPropertyName("DocumentType")]
        public string DocumentType { get; set; }

        [JsonPropertyName("DocumentNumber")]
        public string DocumentNumber { get; set; }
    }

    public class AVVRegistrationAddress
    {
        [JsonPropertyName("LocationCode")]
        public object LocationCode { get; set; }

        [JsonPropertyName("Region")]
        public string Region { get; set; }

        [JsonPropertyName("Community")]
        public string Community { get; set; }

        [JsonPropertyName("Residence")]
        public string Residence { get; set; }

        [JsonPropertyName("Street")]
        public string Street { get; set; }

        [JsonPropertyName("Building")]
        public string Building { get; set; }

        [JsonPropertyName("BuildingType")]
        public string BuildingType { get; set; }

        [JsonPropertyName("Apartment")]
        public string Apartment { get; set; }
    }

    public class SingleOrArrayConverter : JsonConverter<List<AVVDocument>>
    {

        public override List<AVVDocument> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var list = new List<AVVDocument>();
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                reader.Read();
                while (reader.TokenType != JsonTokenType.EndArray)
                {
                    list.Add(JsonSerializer.Deserialize<AVVDocument>(ref reader, options));
                    reader.Read();
                }
            }
            else
                list.Add(JsonSerializer.Deserialize<AVVDocument>(ref reader, options));

            return list;
        }

        public override void Write(Utf8JsonWriter writer, List<AVVDocument> value, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }
    }

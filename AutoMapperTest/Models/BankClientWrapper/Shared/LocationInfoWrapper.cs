using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Shared
{
    public class LocationInfoWrapper
    {
        public int AddressType { get; set; }
        public required string AddressTypeName { get; set; }
        public string? PostalCode { get; set; }
        public required string CountryAlphaCode { get; set; }
        public required string RegionCode { get; set; }
        public Dictionary<Language, string> Province { get; set; }
        public Dictionary<Language, string> District { get; set; }
        public string CountyCode { get; set; }
        public string CityId { get; set; }
        public Dictionary<Language, string> City { get; set; }
        public Dictionary<Language, string> Address { get; set; }
        public Dictionary<Language, string> Street { get; set; }
        public string Building { get; set; }
        public string Apartment { get; set; }
        public string RegState { get; set; }
        public Dictionary<Language, string> Corprovince { get; set; }
        public string CountryAlpha3Code { get; set; }
    }
}

using ClientTest.Models;

namespace ClientTest.WrapperModels
{
    public class LocationInfoWrapper
    {
        public int AddressType { get; set; }
        public string AddressTypeName { get; set; }
        public string PostalCode { get; set; }
        public string CountryAlphaCode { get; set; }
        public string RegionCode { get; set; }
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

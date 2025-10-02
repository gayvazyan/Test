using ClientTest.WrapperModels;

namespace ClientTest.Models
{
    public class LocationInfo
    {
        public string AddressType { get; set; }
        public string AddressTypeName { get; set; }
        public string PostalCode { get; set; }
        public string CountryAlphaCode { get; set; }
        public string RegionCode { get; set; }
        public LangValueTranslations Province { get; set; }
        public LangValueTranslations District { get; set; }
        public string CountyCode { get; set; }
        public string CityId { get; set; }
        public LangValueTranslations City { get; set; }
        public LangValueTranslations Address { get; set; }
        public LangValueTranslations Street { get; set; }
        public string Building { get; set; }
        public string Apartment { get; set; }
        public string RegState { get; set; }
        public LangValueTranslations Corprovince { get; set; }
        public string CountryAlpha3Code { get; set; }
    }
}

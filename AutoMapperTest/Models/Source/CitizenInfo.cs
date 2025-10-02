namespace EkengAdapter.Application.Models
{
    public class CitizenInfo
    {
        public string LastName { get; set; }

        public string FirstName { get; set; }

        public string SSN { get; set; }

        public PassportData PassportData { get; set; }

        public string ECivil { get; set; }

        public string VehicleInfo { get; set; }

        public string DrivingLicense { get; set; }

        public string ERegister { get; set; }

        public string CesData { get; set; }
    }

    public class PassportData
    {
        public string PNum { get; set; }

        public string SSNIndicator { get; set; }

        public string Photo { get; set; }

        public string IsDead { get; set; }

        public List<AVVDocumentD> AVVDocuments { get; set; }

        public AVVRegistrationAddressD AVVRegistrationAddress { get; set; }
    }

    public class AVVDocumentD
    {
        public DocumentIdentifierD DocumentIdentifier { get; set; }

        public string DocumentDepartment { get; set; }

        public CitizenshipD Citizenship { get; set; }

        public string LastName { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string EnglishLastName { get; set; }

        public string EnglishFirstName { get; set; }

        public string EnglishMiddleName { get; set; }

        public string BirthDate { get; set; }

        public string Gender { get; set; }

        public string IssuanceDate { get; set; }

        public string ValidityDate { get; set; }
    }

    public class AVVRegistrationAddressD
    {
        public object LocationCode { get; set; }

        public string Region { get; set; }

        public string Community { get; set; }

        public string Residence { get; set; }

        public string Street { get; set; }

        public string Building { get; set; }

        public string BuildingType { get; set; }

        public string Apartment { get; set; }
    }

    public class DocumentIdentifierD
    {
        public string DocumentType { get; set; }

        public string DocumentNumber { get; set; }
    }
    public class CitizenshipD
    {
        public string CountryName { get; set; }

        public string CountryCode { get; set; }
    }
}

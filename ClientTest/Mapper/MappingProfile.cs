using AutoMapper;
using ClientTest.Extensions;
using ClientTest.Models;
using ClientTest.Models.Request;
using ClientTest.Models.Response;
using ClientTest.WrapperModels;
using ClientTest.WrapperModels.Request;
using ClientTest.WrapperModels.Response;


namespace ClientTest.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<LocationInfo, LocationInfoWrapper>()
               .ForMember(dest => dest.Province, opt => opt.MapFrom(src => src.Province.Translation.MapToLanguageDictionary()))
               .ForMember(dest => dest.District, opt => opt.MapFrom(src => src.District.Translation.MapToLanguageDictionary()))
               .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City.Translation.MapToLanguageDictionary()))
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address.Translation.MapToLanguageDictionary()))
               .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Street.Translation.MapToLanguageDictionary()))
               .ForMember(dest => dest.Corprovince, opt => opt.MapFrom(src => src.Corprovince.Translation.MapToLanguageDictionary()));

            CreateMap<DocumentInfo, DocumentInfoWrapper>()
                .ForMember(dest => dest.DocTypeName, opt => opt.MapFrom(src => src.DocTypeName.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDate.MapStringToDate()))
                .ForMember(dest => dest.DocTimeUpDate, opt => opt.MapFrom(src => src.DocTimeUpDate.MapStringToDate()));


            CreateMap<GetClientInfoRequestWrapper, GetClientInfoRequest>();

            CreateMap<ClientInfo, ClientInfoWrapper>()
                .ForMember(dest => dest.SurName, opt => opt.MapFrom(src => src.SurName.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.PatrName, opt => opt.MapFrom(src => src.PatrName.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Sex.MapSexToGender()))
                .ForMember(dest => dest.BirthDay, opt => opt.MapFrom(src => src.BirthDay.MapStringToDateTime()))
                .ForMember(dest => dest.BirthPlace, opt => opt.MapFrom(src => src.BirthPlace.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.TariffPlan, opt => opt.MapFrom(src => src.TariffPlan.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.OfficeName, opt => opt.MapFrom(src => src.OfficeName.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.OpenDate, opt => opt.MapFrom(src => src.OpenDate.MapStringToDateTime()))
                .ForMember(dest => dest.IsBankEmployee, opt => opt.MapFrom(src => src.IsBankEmployee.MapStringToBool()));

            CreateMap<SendMailRequestWrapper, SendMailRequest>();
            CreateMap<SendMailResponse, SendMailResponseWrapper>();

            CreateMap<GetBankStateRequestWrapper, GetBankStateRequest>();
            CreateMap<GetBankStateResponse, GetBankStateResponseWrapper>()
                 .ForMember(dest => dest.Today, opt => opt.MapFrom(src => src.Today.MapStringToDateTime()))
                 .ForMember(dest => dest.Workday, opt => opt.MapFrom(src => src.Workday.MapStringToDateTime()));

            CreateMap<SetContractRequestWrapper, SetContractRequest>()
                .ForMember(dest => dest.AgreementDate, opt => opt.MapFrom(src => src.AgreementDate.MapDateTimeToString()))
                .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.ProductType.MapEnumAsValueToString()))
                .ForMember(dest => dest.ContractStartDate, opt => opt.MapFrom(src => src.ContractStartDate.MapDateTimeToString()))
                .ForMember(dest => dest.ContractEndDate, opt => opt.MapFrom(src => src.ContractEndDate.MapDateTimeToString()))
                .ForMember(dest => dest.FirstPayDate, opt => opt.MapFrom(src => src.FirstPayDate.MapDateTimeToString()));

            CreateMap<SetContractResponse, SetContractResponseWrapper>();

        }

    }




}

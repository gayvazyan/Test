using AutoMapper;
using AutoMapperTest.Extensions;
using AutoMapperTest.Models;
using AutoMapperTest.Models.BankClientWrapper.Request;
using AutoMapperTest.Models.BankClientWrapper.Response;
using AutoMapperTest.Models.BankClientWrapper.Shared;
using AutoMapperTest.Models.Requests;
using AutoMapperTest.Models.Responses;
using AutoMapperTest.Models.Shared;


namespace AutoMapperTest.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<ModelProto, IModelDesct>();
            //CreateMap<LanguageProto, Language>()
            //    .ConvertUsingEnumMapping(opt => opt.MapByName());

            CreateMap<InternalTransferRequestWrapper, InternalTransferRequest>()
               .ForMember(dest => dest.Lang, opt => opt.MapFrom(src => src.Lang.MapEnumAsValueToString()))
               .ForMember(dest => dest.RId, opt => opt.MapFrom(src => src.RequestId))
               .ForMember(dest => dest.ComissionOnly, opt => opt.MapFrom(src => src.CommissionOnly.MapBoolToString()))
               .ForMember(dest => dest.IsRealTime, opt => opt.MapFrom(src => !src.IsRealTime))
               .AfterMap((src, dest) =>
               {
                   dest.Client = "ibank";
               });

            CreateMap<InternalTransferResponse, InternalTransferResponseWrapper>();

            CreateMap<ExternalTransferRequestWrapper, ExternalTransferRequest>()
                .ForMember(dest => dest.Lang, opt => opt.MapFrom(src => src.Lang.MapEnumAsValueToString()))
                .ForMember(dest => dest.IsRealTime, opt => opt.MapFrom(src => !src.IsRealtime))
                .ForMember(dest => dest.ExternalTransferParameters, opt => opt.MapFrom(src => new ExternalTransferParameters
                {
                    SourceProductType = src.SourceProductType.ToString(),
                    Value = src.Amount.ToString("0.00"),
                    CurrencyCode = src.SourceProductCurrency,
                    CommissionOnly = src.CommissionOnly.MapBoolToString(),
                    Rate = src.Rate.ToString()!,
                    CommissionAccount = src.CommissionAccount ?? string.Empty,
                }))
                .AfterMap((src, dest) =>
                {
                    dest.Client = "ibank";
                });

            CreateMap<ExternalTransferResponse, ExternalTransferResponseWrapper>()
               .ForMember(dest => dest.IsRealTime, opt => opt.MapFrom(src => !src.IsRealTime));

            CreateMap<InternationalTransferRequestWrapper, InternationalTransferRequest>()
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Amount.ToString("0.00")))
                .ForMember(dest => dest.CommissionOnly, opt => opt.MapFrom(src => src.CommissionOnly.MapBoolToString()))
                .ForMember(dest => dest.TrfSphere, opt => opt.MapFrom(src => src.TransferSphere))
                .ForMember(dest => dest.InfoForRec, opt => opt.MapFrom(src => src.InfoForReciever))
                .ForMember(dest => dest.MediatorAcc, opt => opt.MapFrom(src => src.MediatorBankAccount))
                .ForMember(dest => dest.RId, opt => opt.MapFrom(src => src.RequestId))
                 .AfterMap((src, dest) =>
                 {
                     dest.Client = "ibank";
                 });

            CreateMap<InternationalTransferResponse, InternationalTransferResponseWrapper>();

            CreateMap<GetRequestIdResponse, GetRequestIdResponseWrapper>();

            CreateMap<GetRequestIdRequestWrapper, GetRequestIdRequest>();

            CreateMap<GetClientAccountsInfoRequestWrapper, GetClientAccountsInfoRequest>()
                .ForMember(dest => dest.Account, opt => opt.MapFrom(src => src.AccountIds.ConvertAll(a => new AccountClientInfo
                {
                    AccountId = a
                })));

            CreateMap<ClientAccountInfo, AccountInfoWrapper>()
                .ForMember(dest => dest.AccountTypeName, opt => opt.MapFrom(src => src.AccountType.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.AccountCategoryName, opt => opt.MapFrom(src => src.AccountCategoryName.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.CreditAllowed, opt => opt.MapFrom(src => src.CreditAllowed.MapStringToBool()))
                .ForMember(dest => dest.DebitAllowed, opt => opt.MapFrom(src => src.DebitAllowed.MapStringToBool()))
                .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.State.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.IsOpen, opt => opt.MapFrom(src => src.IsOpen.MapStringToBool()))
                .ForMember(dest => dest.IsLocked, opt => opt.MapFrom(src => src.IsLocked.MapStringToBool()))
                .ForMember(dest => dest.Equivalent, opt => opt.MapFrom(src => src.Eqa))
                .ForMember(dest => dest.AccessName, opt => opt.MapFrom(src => src.Accesses.Translation.MapToLanguageDictionary()))
                .ForMember(dest => dest.MaxDebitAmount, opt => opt.MapFrom(src => src.Maxdebit))
                .ForMember(dest => dest.BalanceLimit, opt => opt.MapFrom(src => src.Ballimit))
                .ForMember(dest => dest.PurchaseRate, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.PurchaseRate) ? src.PurchaseRate : default));

            CreateMap<LocationInfo, LocationInfoWrapper>()
                 .ForMember(dest => dest.Province, opt => opt.MapFrom(src => src.Province.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.District, opt => opt.MapFrom(src => src.District.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Street.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.Corprovince, opt => opt.MapFrom(src => src.Corprovince.Translation.MapToLanguageDictionary()));

            CreateMap<DocumentInfo, DocumentInfoWrapper>()
                .ForMember(dest => dest.DocTypeName, opt => opt.MapFrom(src => src.DocTypeName.Translation.MapToLanguageDictionary()));

            CreateMap<GetCardInfoRequestWrapper, GetCardInfoRequest>()
                .ForMember(dest => dest.Lang, opt => opt.MapFrom(src => src.Lang.MapEnumAsValueToString()));

            CreateMap<GetCardInfoResponse, GetCardInfoResponseWrapper>()
                .ForMember(dest => dest.MainType, opt => opt.MapFrom(src => src.Main))
                .ForMember(dest => dest.SendSms, opt => opt.MapFrom(src => src.Sendsms.MapStringToBool()))
                .ForMember(dest => dest.SendEmail, opt => opt.MapFrom(src => src.Sendemail.MapStringToBool()))
                .ForMember(dest => dest.LimitCashCount, opt => opt.MapFrom(src => src.LimCashCnt))
                .ForMember(dest => dest.LimitCashAmount, opt => opt.MapFrom(src => src.LimCashAmo))
                .ForMember(dest => dest.ServiceAmount, opt => opt.MapFrom(src => src.Srvcamount))
                .ForMember(dest => dest.CommissionGroup, opt => opt.MapFrom(src => src.Commisgroup));

            CreateMap<CurrencyBalance, CurrencyBalanceWrapper>();

            CreateMap<OverdraftCardInfo, OverdraftCardInfoWrapper>();

            CreateMap<GetCrossRateRequestWrapper, GetCrossRateRequest>();

            CreateMap<GetCrossRateResponse, GetCrossRateResponseWrapper>();

            CreateMap<GetCurrencyListRequestWrapper, GetCurrencyListRequest>();

            CreateMap<CurrencyInfo, CurrencyInfoWrapper>()
                 .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.SecondaryName, opt => opt.MapFrom(src => src.SecondaryName.Translation.MapToLanguageDictionary()));

            CreateMap<GetClientByIdRequestWrapper, GetClientByIdRequest>();

            CreateMap<GetClientByIdResponse, GetClientByIdResponseWrapper>()
                 .ForMember(dest => dest.SurName, opt => opt.MapFrom(src => src.SurName.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.PatrName, opt => opt.MapFrom(src => src.PatrName.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Sex))
                 .ForMember(dest => dest.BirthPlace, opt => opt.MapFrom(src => src.BirthPlace.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.Citizenship, opt => opt.MapFrom(src => src.Citizenship.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.TariffPlan, opt => opt.MapFrom(src => src.TariffPlan.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.OfficeName, opt => opt.MapFrom(src => src.OfficeName.Translation.MapToLanguageDictionary()))
                 .ForMember(dest => dest.Locations, opt => opt.MapFrom(src => src.Location))
                 .ForMember(dest => dest.Documents, opt => opt.MapFrom(src => src.Document));


            CreateMap<BaseErrorResponse, BaseErrorResponseWrapper>()
                  .ForMember(dest => dest.ErrorText, opt => opt.MapFrom(src => src.ErrorText.MapToLanguageDictionary()));

            CreateMap<GetClientInfoResponse, GetClientInfoResponseWrapper>();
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

        }

    }

    public class AutoMapperConfig
    {
        public static IMapper Initialize()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            return config.CreateMapper();
        }
    }


}

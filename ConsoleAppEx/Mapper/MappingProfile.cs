using AutoMapper;
using ConsoleAppEx.Enums;
using ConsoleAppEx.Extensions;
using ConsoleAppEx.Models;


namespace ConsoleAppEx.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BaseErrorResponse, BaseErrorResponseWrapper>()
                  .ForMember(dest => dest.ErrorCode, opt => opt.MapFrom(src => int.Parse(src.ErrorCode)))
                  .ForMember(dest => dest.ErrorType, opt => opt.MapFrom(src => Enum.Parse<ErrorType>(src.ErrorType)))
                  .ForMember(dest => dest.ErrorText, opt => opt.MapFrom(src => src.ErrorText.MapToLanguageDictionary()));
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

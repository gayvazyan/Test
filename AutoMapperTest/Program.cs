using AutoMapper;
using EkengAdapter.Application.Models;
using EkengAdapter.Infrastructure.Models.Responses;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {

        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<GetCitizenInfoBySsnResult, CitizenInfo>();
            cfg.CreateMap<PassportData, PassportDataD>()
                .ForMember(d => d.AVVDocuments, opt => opt.MapFrom(src => src.AVVDocuments.AVVDocument));
            cfg.CreateMap<AVVRegistrationAddress, AVVRegistrationAddressD>();
            cfg.CreateMap<AVVDocument, AVVDocumentD>();
            cfg.CreateMap<Citizenship, CitizenshipD>();
            cfg.CreateMap<DocumentIdentifier, DocumentIdentifierD>();
        });

        IMapper _mapper = config.CreateMapper();

        var ttt = "{\"AVVDocuments\":{\"AVVDocument\":[{\"ValidityDate\":\"07/05/2031\"}]}}\r\n";

        var setContractRequest = JsonSerializer.Deserialize<GetCitizenInfoBySsnResult>(ttt);

        var dest = _mapper.Map<GetCitizenInfoBySsnResult>(setContractRequest);

        Console.ReadLine();
    }
}


using AutoMapper;
using ClientTest.Mapper;
using ClientTest.Services;
using ClientTest.WrapperModels.Response;


// start config Auto mapper 
var config = new MapperConfiguration(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

var mapper = config.CreateMapper();
// end config Auto mapper





var httpCall = new HttpClientService(new HttpClient());

var test = await httpCall.GetClientInfo(new ClientTest.Models.Request.GetClientInfoRequest
{
    ClientId = "67826"
});

var ttt = test.FirstOrDefault();

var testWrapper = mapper.Map<GetClientInfoResponseWrapper>(test);


Console.ReadLine();

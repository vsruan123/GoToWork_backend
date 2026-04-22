using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;

namespace API.MapperProfiles.StorekeeperProfile;

public class ApiStorekeeperProfile : Profile
{
    public ApiStorekeeperProfile()
    {
        CreateMap<ResponseStorekeeperDTO, StorekeeperResponse>();
        CreateMap<CreateStorekeeperRequest, CreateStorekeeperDTO>();
        CreateMap<UpdateStorekeeperRequest, UpdateStorekeeperDTO>();
    }
}

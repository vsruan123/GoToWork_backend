using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;

namespace API.MapperProfiles;

public class ApiRequirementProfile : Profile
{
    public ApiRequirementProfile()
    {
        CreateMap<ResponseRequirementDTO, RequirementResponse>();
        CreateMap<CreateRequirementRequest, CreateRequirementDTO>();
        CreateMap<UpdateRequirementRequest, UpdateRequirementDTO>();
    }
}

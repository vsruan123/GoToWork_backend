using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.MachineDTO;

namespace API.MapperProfiles.StorekeeperProfile;

public class ApiMachineProfile : Profile
{
    public ApiMachineProfile()
    {
        CreateMap<ResponseMachineDTO, MachineResponse>();
        CreateMap<CreateMachineRequest, CreateMachineDTO>();
        CreateMap<UpdateMachineRequest, UpdateMachineDTO>();
    }
}

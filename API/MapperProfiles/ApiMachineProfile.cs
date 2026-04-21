using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;

namespace API.MapperProfiles;

public class ApiMachineProfile : Profile
{
    public ApiMachineProfile()
    {
        CreateMap<ResponseMachineDTO, MachineResponse>();
        CreateMap<CreateMachineRequest, CreateMachineDTO>();
        CreateMap<UpdateMachineRequest, UpdateMachineDTO>();
    }
}

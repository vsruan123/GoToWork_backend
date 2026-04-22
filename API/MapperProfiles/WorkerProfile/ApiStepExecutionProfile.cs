using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.StepExecutionDTO;

namespace API.MapperProfiles.WorkerProfile;

public class ApiStepExecutionProfile : Profile
{
    public ApiStepExecutionProfile()
    {
        CreateMap<ResponseStepExecutionDTO, StepExecutionResponse>();
        CreateMap<CreateStepExecutionRequest, CreateStepExecutionDTO>();
        CreateMap<UpdateStepExecutionRequest, UpdateStepExecutionDTO>();
    }
}

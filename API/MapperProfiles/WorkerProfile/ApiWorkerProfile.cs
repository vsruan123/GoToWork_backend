using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.WorkerDTO;

namespace API.MapperProfiles.WorkerProfile;

public class ApiWorkerProfile : Profile
{
    public ApiWorkerProfile()
    {
        CreateMap<ResponseWorkerDTO, WorkerResponse>();
        CreateMap<CreateWorkerRequest, CreateWorkerDTO>();
        CreateMap<UpdateWorkerRequest, UpdateWorkerDTO>();
    }
}

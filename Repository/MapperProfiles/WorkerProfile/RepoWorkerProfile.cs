using AutoMapper;
using BusinessLogic.DTO.WorkerDTO;
using Repository.Domain.Worker;

namespace Repository.MapperProfiles.WorkerProfile;

public class RepoWorkerProfile : Profile
{
    public RepoWorkerProfile()
    {
        CreateMap<RepositoryWorkerDTO, Worker>();
        CreateMap<Worker, RepositoryWorkerDTO>();
    }
}

using AutoMapper;
using BusinessLogic.DTO.StepExecutionDTO;
using Repository.Domain.Worker;

namespace Repository.MapperProfiles.WorkerProfile;

public class RepoStepExecutionProfile : Profile
{
    public RepoStepExecutionProfile()
    {
        CreateMap<RepositoryStepExecutionDTO, StepExecution>();
        CreateMap<StepExecution, RepositoryStepExecutionDTO>();
    }
}

using AutoMapper;
using BusinessLogic.DTO.ProductionDTO;
using Repository.Domain.Worker;

namespace Repository.MapperProfiles.WorkerProfile;

public class RepoProductionProfile : Profile
{
    public RepoProductionProfile()
    {
        CreateMap<RepositoryProductionDTO, Production>();
        CreateMap<Production, RepositoryProductionDTO>();
    }
}

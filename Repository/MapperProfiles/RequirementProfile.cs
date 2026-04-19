using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles;

public class RequirementProfile : Profile
{
    public RequirementProfile() {
        CreateMap<RepositoryRequirementDTO, Requirement>();
        CreateMap<Requirement, RepositoryRequirementDTO>();
    }
}

using AutoMapper;
using BusinessLogic.DTO.RequirementDTO;
using BusinessLogic.Domain.Storekeeper;

namespace BusinessLogic.MapperProfiles;

public class RepoRequirementProfile : Profile
{
    public RepoRequirementProfile() {
        CreateMap<RepositoryRequirementDTO, Requirement>();
        CreateMap<Requirement, RepositoryRequirementDTO>();
    }
}

using AutoMapper;
using BusinessLogic.DTO.RequirementDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles.StorekeeperProfile;

public class RepoRequirementProfile : Profile
{
    public RepoRequirementProfile() {
        CreateMap<RepositoryRequirementDTO, Requirement>();
        CreateMap<Requirement, RepositoryRequirementDTO>();
    }
}

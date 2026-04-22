using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles.StorekeeperProfile;

public class RepoStorekeeperProfile : Profile
{
    public RepoStorekeeperProfile() {
        CreateMap<RepositoryStorekeeperDTO, Storekeeper>();
        CreateMap<Storekeeper, RepositoryStorekeeperDTO>();
    }
}

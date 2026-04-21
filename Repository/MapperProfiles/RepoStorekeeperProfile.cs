using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;
using BusinessLogic.Domain.Storekeeper;

namespace BusinessLogic.MapperProfiles;

public class RepoStorekeeperProfile : Profile
{
    public RepoStorekeeperProfile() {
        CreateMap<RepositoryStorekeeperDTO, Storekeeper>();
        CreateMap<Storekeeper, RepositoryStorekeeperDTO>();
    }
}

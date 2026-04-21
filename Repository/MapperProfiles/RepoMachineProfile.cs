using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles;

public class RepoMachineProfile : Profile
{
    public RepoMachineProfile()
    {
        CreateMap<RepositoryMachineDTO, Machine>();
        CreateMap<Machine, RepositoryMachineDTO>();
    }
}

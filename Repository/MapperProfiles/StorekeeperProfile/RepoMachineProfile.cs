using AutoMapper;
using BusinessLogic.DTO.MachineDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles.StorekeeperProfile;

public class RepoMachineProfile : Profile
{
    public RepoMachineProfile()
    {
        CreateMap<RepositoryMachineDTO, Machine>();
        CreateMap<Machine, RepositoryMachineDTO>();
    }
}

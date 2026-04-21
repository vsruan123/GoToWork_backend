using AutoMapper;
using BusinessLogic.DTO.MachineDTO;
using BusinessLogic.Domain.Storekeeper;

namespace BusinessLogic.MapperProfiles;

public class RepoMachineProfile : Profile
{
    public RepoMachineProfile()
    {
        CreateMap<RepositoryMachineDTO, Machine>();
        CreateMap<Machine, RepositoryMachineDTO>();
    }
}

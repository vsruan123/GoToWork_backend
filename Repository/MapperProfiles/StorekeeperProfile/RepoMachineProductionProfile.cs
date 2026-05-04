using AutoMapper;
using BusinessLogic.DTO.MachineProductionDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles.StorekeeperProfile;

public class RepoMachineProductionProfile : Profile
{
    public RepoMachineProductionProfile()
    {
        CreateMap<RepositoryMachineProductionDTO, MachineProduction>();
        CreateMap<MachineProduction, RepositoryMachineProductionDTO>();
    }
}

using AutoMapper;
using BusinessLogic.DTO.ProductMachineDTO;
using BusinessLogic.Domain.Storekeeper;

namespace BusinessLogic.MapperProfiles;

public class RepoProductMachineProfile : Profile
{
    public RepoProductMachineProfile()
    {
        CreateMap<RepositoryProductMachineDTO, ProductMachine>();
        CreateMap<ProductMachine, RepositoryProductMachineDTO>();
    }
}

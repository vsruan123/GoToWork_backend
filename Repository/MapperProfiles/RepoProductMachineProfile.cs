using AutoMapper;
using BusinessLogic.DTO.ProductMachineDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles;

public class RepoProductMachineProfile : Profile
{
    public RepoProductMachineProfile()
    {
        CreateMap<RepositoryProductMachineDTO, ProductMachine>();
        CreateMap<ProductMachine, RepositoryProductMachineDTO>();
    }
}

using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles;

public class RepoProductProfile : Profile
{
    public RepoProductProfile()
    {
        CreateMap<RepositoryProductDTO, Product>()
            .ForMember(x => x.ProductMachines, x => x.MapFrom(y => y.Machines));
        CreateMap<Product, RepositoryProductDTO>()
            .ForMember(x => x.Machines, x => x.MapFrom(y => y.ProductMachines));
    }
}

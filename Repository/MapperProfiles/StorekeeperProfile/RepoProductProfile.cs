using AutoMapper;
using BusinessLogic.DTO.ProductDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles.StorekeeperProfile;

public class RepoProductProfile : Profile
{
    public RepoProductProfile()
    {
        CreateMap<RepositoryProductDTO, Product>()
            .ForMember(x => x.ProductMachines, x => x.MapFrom(y => y.Machines))
            .ForMember(x => x.ProductMachines, x => x.MapFrom(y => y.Machines));
        CreateMap<Product, RepositoryProductDTO>()
            .ForMember(x => x.Productions, x => x.MapFrom(y => y.ProductionProducts))
            .ForMember(x => x.Machines, x => x.MapFrom(y => y.ProductMachines));
    }
}

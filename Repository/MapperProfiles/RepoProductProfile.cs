using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;
using Repository.Domain.Storekeeper;

namespace Repository.MapperProfiles;

public class RepoProductProfile : Profile
{
    public RepoProductProfile()
    {
        CreateMap<RepositoryProductDTO, Product>();
        CreateMap<Product, RepositoryProductDTO>();
    }
}

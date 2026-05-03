using AutoMapper;
using BusinessLogic.DTO.ProductionProductDTO;
using Repository.Domain;

namespace Repository.MapperProfiles;

public class RepoProductionProductProfile : Profile
{
    public RepoProductionProductProfile()
    {
        CreateMap<RepositoryProductionProductDTO, ProductionProduct>();
        CreateMap<ProductionProduct, RepositoryProductionProductDTO>();
    }
}

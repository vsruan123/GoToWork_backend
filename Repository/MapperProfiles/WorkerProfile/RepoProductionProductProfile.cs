using AutoMapper;
using BusinessLogic.DTO.ProductionProductDTO;
using Repository.Domain.Worker;

namespace Repository.MapperProfiles.ProductionProductProfile;

public class RepoProductionProductProfile : Profile
{
    public RepoProductionProductProfile()
    {
        CreateMap<RepositoryProductionProductDTO, ProductionProduct>();
        CreateMap<ProductionProduct, RepositoryProductionProductDTO>();
    }
}

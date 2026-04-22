using AutoMapper;
using BusinessLogic.DTO.ProductionWorkpieceDTO;
using Repository.Domain.Worker;

namespace Repository.MapperProfiles.ProductionWorkpieceProfile;

public class RepoProductionWorkpieceProfile : Profile
{
    public RepoProductionWorkpieceProfile()
    {
        CreateMap<RepositoryProductionWorkpieceDTO, ProductionWorkpiece>();
        CreateMap<ProductionWorkpiece, RepositoryProductionWorkpieceDTO>();
    }
}

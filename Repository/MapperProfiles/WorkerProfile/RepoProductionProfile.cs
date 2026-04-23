using AutoMapper;
using BusinessLogic.DTO.ProductionDTO;
using Repository.Domain.Worker;

namespace Repository.MapperProfiles.WorkerProfile;

public class RepoProductionProfile : Profile
{
    public RepoProductionProfile()
    {
        CreateMap<RepositoryProductionDTO, Production>()
            .ForMember(x => x.ProductionProducts, x => x.MapFrom(y => y.Products))
            .ForMember(x => x.ProductionWorkpieces, x => x.MapFrom(y => y.Workpieces));
        CreateMap<Production, RepositoryProductionDTO>()
            .ForMember(x => x.Products, x => x.MapFrom(y => y.ProductionProducts))
            .ForMember(x => x.Workpieces, x => x.MapFrom(y => y.ProductionWorkpieces));
    }
}

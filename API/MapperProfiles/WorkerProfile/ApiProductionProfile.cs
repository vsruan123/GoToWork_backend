using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.ProductionDTO;

namespace API.MapperProfiles.WorkerProfile;

public class ApiProductionProfile : Profile
{
    public ApiProductionProfile()
    {
        CreateMap<ResponseProductionDTO, ProductionResponse>();
        CreateMap<CreateProductionRequest, CreateProductionDTO>();
        CreateMap<UpdateProductionRequest, UpdateProductionDTO>();
    }
}

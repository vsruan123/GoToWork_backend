using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;

namespace API.MapperProfiles;

public class ApiProductProfile : Profile
{
    public ApiProductProfile()
    {
        CreateMap<ResponseProductDTO, ProductResponse>();
        CreateMap<CreateProductRequest, CreateProductDTO>();
        CreateMap<UpdateProductRequest, UpdateProductDTO>();
    }
}

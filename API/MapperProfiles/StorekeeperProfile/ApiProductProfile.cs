using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.ProductDTO;

namespace API.MapperProfiles.StorekeeperProfile;

public class ApiProductProfile : Profile
{
    public ApiProductProfile()
    {
        CreateMap<ResponseProductDTO, ProductResponse>();
        CreateMap<CreateProductRequest, CreateProductDTO>();
        CreateMap<UpdateProductRequest, UpdateProductDTO>();
    }
}

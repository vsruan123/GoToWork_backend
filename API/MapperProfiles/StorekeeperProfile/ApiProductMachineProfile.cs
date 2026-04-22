using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.ProductMachineDTO;

namespace API.MapperProfiles.StorekeeperProfile;

public class ApiProductMachineProfile : Profile
{
    public ApiProductMachineProfile()
    {
        CreateMap<ResponseProductMachineDTO, ProductMachineResponse>();
        CreateMap<CreateProductMachineRequest, CreateProductMachineDTO>();
        CreateMap<UpdateProductMachineRequest, UpdateProductMachineDTO>();
    }
}

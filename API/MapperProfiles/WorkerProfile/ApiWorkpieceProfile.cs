using API.RequestModels;
using API.ResponseModels;
using AutoMapper;
using BusinessLogic.DTO.WorkpieceDTO;

namespace API.MapperProfiles.WorkerProfile;

public class ApiWorkpieceProfile : Profile
{
    public ApiWorkpieceProfile()
    {
        CreateMap<ResponseWorkpieceDTO, WorkpieceResponse>();
        CreateMap<CreateWorkpieceRequest, CreateWorkpieceDTO>();
        CreateMap<UpdateWorkpieceRequest, UpdateWorkpieceDTO>();
    }
}

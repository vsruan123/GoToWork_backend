using AutoMapper;
using BusinessLogic.DTO.WorkpieceDTO;
using Repository.Domain.Worker;

namespace Repository.MapperProfiles.WorkerProfile;

public class RepoWorkpieceProfile : Profile
{
    public RepoWorkpieceProfile()
    {
        CreateMap<RepositoryWorkpieceDTO, Workpiece>();
        CreateMap<Workpiece, RepositoryWorkpieceDTO>();
    }
}

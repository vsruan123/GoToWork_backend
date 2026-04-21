using BusinessLogic.DTO.WorkpieceDTO;

namespace BusinessLogic.Repositories.Worker;

public interface IWorkpieceRepository
{
    Task<List<RepositoryWorkpieceDTO>> GetALLAsync(int? workerId = null, int? material = null);
    Task<RepositoryWorkpieceDTO> GetAsync(int? id = null, string? name = null);
    Task CreateAsync(RepositoryWorkpieceDTO dto);
    Task UpdateAsync(RepositoryWorkpieceDTO dto);
    Task DeleteAsync(int id);
}

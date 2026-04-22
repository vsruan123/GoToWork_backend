using BusinessLogic.DTO.WorkerDTO;

namespace BusinessLogic.Repositories.Worker;

public interface IWorkerRepository
{
    Task<List<RepositoryWorkerDTO>> GetALLAsync(bool isDelete = false);
    Task<RepositoryWorkerDTO> GetAsync(int? id = null, string? login = null, string? email = null);
    Task<bool> LoginAsync(string login, string pass);
    Task CreateAsync(RepositoryWorkerDTO dto);
    Task UpdateAsync(RepositoryWorkerDTO dto);
    Task DeleteAsync(int id);
}

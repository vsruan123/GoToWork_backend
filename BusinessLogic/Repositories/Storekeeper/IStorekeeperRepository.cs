using BusinessLogic.DTO.StorekeeperDTO;

namespace BusinessLogic.Repositories.Storekeeper;

public interface IStorekeeperRepository
{
    Task<List<RepositoryStorekeeperDTO>> GetALLAsync(bool isDelete = false);
    Task<RepositoryStorekeeperDTO> GetAsync(int? id = null, string? login = null, string? email = null);
    Task<bool> LoginAsync(string login, string pass);
    Task CreateAsync(RepositoryStorekeeperDTO dto);
    Task UpdateAsync(RepositoryStorekeeperDTO dto);
    Task DeleteAsync(int id);
}

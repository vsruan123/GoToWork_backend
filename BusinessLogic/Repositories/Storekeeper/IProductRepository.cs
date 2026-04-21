using BusinessLogic.DTO.StorekeeperDTO;

namespace Repository.Repositories.Storekeeper;

public interface IProductRepository
{
    Task<List<RepositoryProductDTO>> GetALLAsync(int? storekeeperId = null);
    Task<RepositoryProductDTO> GetAsync(int? id = null, string? name = null, string? productNumber = null);
    Task CreateAsync(RepositoryProductDTO dto);
    Task UpdateAsync(RepositoryProductDTO dto);
    Task DeleteAsync(int id);
}

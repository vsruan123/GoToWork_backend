using BusinessLogic.DTO.ProductionDTO;

namespace BusinessLogic.Repositories.Worker;

public interface IProductionRepository
{
    Task<List<RepositoryProductionDTO>> GetALLAsync(int? workerId = null/*еще дописать про время*/);
    Task<RepositoryProductionDTO> GetAsync(int? id = null, string? productionNumber = null);
    Task CreateAsync(RepositoryProductionDTO dto);
    Task UpdateAsync(RepositoryProductionDTO dto);
    Task DeleteAsync(int id);
}

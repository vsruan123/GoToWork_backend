using BusinessLogic.DTO.RequirementDTO;

namespace BusinessLogic.Repositories.Storekeeper;

public interface IRequirementRepository
{
    Task<List<RepositoryRequirementDTO>> GetALLAsync(int? storekeeperId = null, int? productId = null, int? typeExecution = null, DateTime? startDateAccept = null, DateTime? endDateAccept = null);
    Task<RepositoryRequirementDTO> GetAsync(int? id = null, string? title = null);
    Task CreateAsync(RepositoryRequirementDTO dto);
    Task UpdateAsync(RepositoryRequirementDTO dto);
    Task DeleteAsync(int id);
}

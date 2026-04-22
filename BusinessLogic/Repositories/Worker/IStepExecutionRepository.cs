using BusinessLogic.DTO.StepExecutionDTO;

namespace BusinessLogic.Repositories.Worker;

public interface IStepExecutionRepository
{
    Task<List<RepositoryStepExecutionDTO>> GetALLAsync(int? workerId = null/*еще дописать про время*/);
    Task<RepositoryStepExecutionDTO> GetAsync(int? id = null, string? name = null);
    Task CreateAsync(RepositoryStepExecutionDTO dto);
    Task UpdateAsync(RepositoryStepExecutionDTO dto);
    Task DeleteAsync(int id);
}

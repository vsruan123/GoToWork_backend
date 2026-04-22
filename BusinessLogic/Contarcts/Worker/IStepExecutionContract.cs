using BusinessLogic.DTO.StepExecutionDTO;

namespace BusinessLogic.Contarct;

public interface IStepExecutionContract
{
    Task<List<ResponseStepExecutionDTO>> GetALLAsync(int? workerId = null /*еще дописать про время*/);
    Task<ResponseStepExecutionDTO> GetAsync(int? id = null, string? name = null);
    Task CreateAsync(CreateStepExecutionDTO dto);
    Task UpdateAsync(UpdateStepExecutionDTO dto);
    Task DeleteAsync(int id);
}

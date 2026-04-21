
using BusinessLogic.DTO.StorekeeperDTO;

namespace BusinessLogic.Contarct;

public interface IRequirementContract
{
    Task<List<ResponseRequirementDTO>> GetALLAsync(int? storekeeperId = null, int? productId = null, string? typeExecution = null, DateTime? startDateAccept = null, DateTime? endDateAccept = null);
    Task<ResponseRequirementDTO> GetAsync(int? id = null, string? title = null);
    Task CreateAsync(CreateRequirementDTO dto);
    Task UpdateAsync(UpdateRequirementDTO dto);
    Task DeleteAsync(int id);
}

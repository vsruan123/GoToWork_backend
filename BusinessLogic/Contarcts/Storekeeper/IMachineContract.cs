
using BusinessLogic.DTO.StorekeeperDTO;

namespace BusinessLogic.Contarct;

public interface IMachineContract
{
    Task<List<ResponseMachineDTO>> GetALLAsync(int? storekeeperId = null, string? status = null, string? typeMaterial = null);
    Task<ResponseMachineDTO> GetAsync(int? id = null, string? serialNumber = null);
    Task LinkToProduction(int machineId, int productionId);
    Task CreateAsync(CreateMachineDTO dto);
    Task UpdateAsync(UpdateMachineDTO dto);
    Task DeleteAsync(int id);
}

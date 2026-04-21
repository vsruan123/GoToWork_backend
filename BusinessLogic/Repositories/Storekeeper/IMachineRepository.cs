using BusinessLogic.DTO.StorekeeperDTO;

namespace Repository.Repositories.Storekeeper;

public interface IMachineRepository
{
    Task<List<RepositoryMachineDTO>> GetALLAsync(int? storekeeperId = null, int? status = null, int? typeMaterial = null);
    Task<RepositoryMachineDTO> GetAsync(int? id = null, string? serialNumber = null);
    Task CreateAsync(RepositoryMachineDTO dto);
    Task UpdateAsync(RepositoryMachineDTO dto);
    Task DeleteAsync(int id);
}

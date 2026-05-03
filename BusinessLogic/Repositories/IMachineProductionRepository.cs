using BusinessLogic.DTO.MachineProductionDTO;

namespace BusinessLogic.Repositories;

public interface IMachineProductionRepository
{
    Task LinkMachineToProduction(int machineId, int productionId);
    Task<RepositoryMachineProductionDTO?> GetMachineProduction(int machineId, int productionId);
}
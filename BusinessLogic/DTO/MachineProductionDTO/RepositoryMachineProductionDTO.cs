using BusinessLogic.DTO.ProductionDTO;
using BusinessLogic.DTO.MachineDTO;

namespace BusinessLogic.DTO.MachineProductionDTO;

public class RepositoryMachineProductionDTO
{
    public int MachineId { get; set; }
    public int ProductionId { get; set; }
    public RepositoryMachineDTO? Machine { get; set; }
    public RepositoryProductionDTO? Production { get; set; }

    public RepositoryMachineProductionDTO() { }
}
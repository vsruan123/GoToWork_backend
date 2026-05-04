using BusinessLogic.DTO.MachineDTO;
using BusinessLogic.DTO.ProductDTO;
using BusinessLogic.DTO.ProductionDTO;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.MachineProductionDTO;

public class RepositoryMachineProductionDTO
{
    public int MachineId { get; set; }
    public int ProductionId { get; set; }
    public RepositoryMachineDTO Machine { get; set; }
    public RepositoryProductionDTO Production { get; set; }

    public RepositoryMachineProductionDTO() { }

    public RepositoryMachineProductionDTO(MachineProduction MachineProduction)
    {
        MachineId = MachineProduction.MachineId;
        ProductionId = MachineProduction.ProductionId;
    }

}

using Model.Enum;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.MachineProductionDTO;

public class RepositoryMachineProductionDTO
{
    public int MachineId { get; set; }
    public int ProductionId { get; set; }
    //public RepositoryProductDTO Product { get; set; }
    //public RepositoryMachineDTO Machine { get; set; }

    public RepositoryMachineProductionDTO() { }

    public RepositoryMachineProductionDTO(MachineProduction productMachine)
    {
        ProductionId = productMachine.ProductionId;
        MachineId = productMachine.MachineId;
    }

}

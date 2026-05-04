using Model.Models.Storekeeper;
using Model.Models.Worker;

namespace BusinessLogic.DTO.MachineProductionDTO;

public class UpdateMachineProductionDTO
{
    public int MachineId { get; set; }
    public int ProductionId { get; set; }

    public MachineProduction ConvertToMachineProduction()
    {
        return new MachineProduction
        {
            ProductionId = ProductionId,
            MachineId = MachineId
        };
    }
}

using Model.Enum;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.MachineProductionDTO;

public class UpdateMachineProductionDTO
{
    public int MachineId { get; set; }
    public int ProductionId { get; set; }

    public MachineProduction ConvertToMachineProduction()
    {
        return new MachineProduction
        {
            MachineId = MachineId,
            ProductionId = ProductionId
        };
    }
}

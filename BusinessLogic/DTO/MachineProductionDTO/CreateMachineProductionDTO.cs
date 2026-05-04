
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.MachineProductionDTO;

public class CreateMachineProductionDTO
{
    public int ProductionId { get; set; }

    public MachineProduction ConvertToMachineProduction()
    {
        return new MachineProduction
        {
            ProductionId = ProductionId
        };
    }
}

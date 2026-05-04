using BusinessLogic.DTO.MachineDTO;
using BusinessLogic.DTO.ProductionDTO;

namespace BusinessLogic.DTO.MachineProductionDTO;

public class ResponseMachineProductionDTO
{
    public int MachineId { get; set; }
    public int ProductionId { get; set; }
    public ResponseMachineDTO Machine { get; set; }
    public ResponseProductionDTO Production { get; set; }


    public ResponseMachineProductionDTO(RepositoryMachineProductionDTO machineProduction)
    {
        MachineId = machineProduction.MachineId;
        ProductionId = machineProduction.ProductionId;
    }

}

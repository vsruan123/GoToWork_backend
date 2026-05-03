using BusinessLogic.DTO.ProductionDTO;
using BusinessLogic.DTO.MachineDTO;

namespace BusinessLogic.DTO.MachineProductionDTO;

public class ResponseMachineProductionDTO
{
    public int MachineId { get; set; }
    public int ProductionId { get; set; }
    public ResponseMachineDTO? Machine { get; set; }
    public ResponseProductionDTO? Production { get; set; }

    public ResponseMachineProductionDTO(RepositoryMachineProductionDTO dto)
    {
        MachineId = dto.MachineId;
        ProductionId = dto.ProductionId;
        if (dto.Machine != null) Machine = new ResponseMachineDTO(dto.Machine);
        if (dto.Production != null) Production = new ResponseProductionDTO(dto.Production);
    }
}
using BusinessLogic.DTO.MachineProductionDTO;
using Model.Enum;

namespace BusinessLogic.DTO.MachineDTO;

public class ResponseMachineDTO
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string Status { get; set; }
    public string Material { get; set; }
    public int StorekeeperId { get; set; }
    public List<ResponseMachineProductionDTO> Productions { get; set; } = [];


    public ResponseMachineDTO(RepositoryMachineDTO machine)
    {
        Id = machine.Id;
        SerialNumber = machine.SerialNumber;
        Status = ((MachineStatus)machine.Status).ToString();
        Material = ((MaterialType)machine.Material).ToString();
        StorekeeperId = machine.StorekeeperId;
        Productions = [.. machine.Productions.Select(x => new ResponseMachineProductionDTO(x))];
    }
}

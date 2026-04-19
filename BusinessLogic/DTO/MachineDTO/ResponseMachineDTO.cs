using Model.Enum;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class ResponseMachineDTO
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public MachineStatus Status { get; set; }
    public MaterialType Material { get; set; }
    public int StorekeeperId { get; set; }

    public ResponseMachineDTO(RepositoryMachineDTO machine)
    {
        Id = machine.Id;
        SerialNumber = machine.SerialNumber;
        Status = (MachineStatus)machine.Status;
        Material = (MaterialType)machine.Material;
        StorekeeperId = machine.StorekeeperId;
    }
}

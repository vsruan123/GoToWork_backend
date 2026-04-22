using BusinessLogic.DTO.MachineProductionDTO;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.MachineDTO;

public class RepositoryMachineDTO
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public int Status { get; set; }
    public int Material { get; set; }
    public int StorekeeperId { get; set; }
    public List<RepositoryMachineProductionDTO> Productions { get; set; } = [];

    public RepositoryMachineDTO() { }

    public RepositoryMachineDTO(Machine machine)
    {
        Id = machine.Id;
        SerialNumber = machine.SerialNumber;
        Status = (int)machine.Status;
        Material = (int)machine.Material;
        StorekeeperId = machine.StorekeeperId;
    }
}

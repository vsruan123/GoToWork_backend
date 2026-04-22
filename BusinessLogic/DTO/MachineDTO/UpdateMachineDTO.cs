using BusinessLogic.DTO.MachineProductionDTO;
using Model.Enum;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.MachineDTO;

public class UpdateMachineDTO
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public int StorekeeperId { get; set; }


    public Machine ConvertToMachine()
    {
        return new Machine
        {
            Id = Id,
            SerialNumber = SerialNumber,
            Status = Enum.Parse<MachineStatus>(Status),
            Material = Enum.Parse<MaterialType>(Material),
            StorekeeperId = StorekeeperId,
        };
    }
}

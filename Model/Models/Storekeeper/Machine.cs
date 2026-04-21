using Model.Enum;

namespace Model.Models.Storekeeper;

public class Machine
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public MachineStatus Status { get; set; }
    public MaterialType Material { get; set; }
    public int StorekeeperId { get; set; }
    public List<MachineProduction> Productions { get; set; } = [];
}

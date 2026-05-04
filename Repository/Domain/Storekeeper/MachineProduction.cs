using Repository.Domain.Worker;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Storekeeper;

public class MachineProduction
{
    [ForeignKey("Machine")]
    public int MachineId { get; set; }

    [ForeignKey("Production")]
    public int ProductionId { get; set; }

    public virtual Machine? Machine { get; set; }
    public virtual Production? Production { get; set; }
}

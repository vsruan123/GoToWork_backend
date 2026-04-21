using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLogic.Domain.Storekeeper;

public class ProductMachine
{
    [ForeignKey("Product")]
    public int ProductId { get; set; }

    [ForeignKey("Machine")]
    public int MachineId { get; set; }

    public virtual Product? Product { get; set; }
    public virtual Machine? Machine { get; set; }
}

using Repository.Domain.Storekeeper;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Worker;

public class ProductionProduct
{
    [ForeignKey("Production")]
    public int ProductionId { get; set; }

    [ForeignKey("Product")]
    public int ProductId { get; set; }

    public virtual Production? Production { get; set; }
    public virtual Product? Product { get; set; }
}

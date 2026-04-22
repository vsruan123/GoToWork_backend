using Repository.Domain.Storekeeper;
using Repository.Domain.Worker;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain;

public class ProductionProduct
{
    [ForeignKey("Production")]
    public int ProductionId { get; set; }

    [ForeignKey("Product")]
    public int ProductId { get; set; }

    public virtual Production? Production { get; set; }
    public virtual Product? Product { get; set; }
}

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Repository.Domain.Storekeeper;
using Repository.Domain.Worker;

namespace Repository.Domain;

[PrimaryKey(nameof(ProductionId), nameof(ProductId))]
public class ProductionProduct
{
    [ForeignKey("Production")]
    public int ProductionId { get; set; }

    [ForeignKey("Product")]
    public int ProductId { get; set; }

    public virtual Production? Production { get; set; }
    public virtual Product? Product { get; set; }
}
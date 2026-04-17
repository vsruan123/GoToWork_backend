using Repository.Domain.Worker;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Storekeeper;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string ProductNumber { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [ForeignKey("Storekeeper")]
    public int StorekeeperId { get; set; }

    public virtual Storekeeper? Storekeeper { get; set; }
    public virtual List<ProductionProduct> ProductionProducts { get; set; } = new List<ProductionProduct>();
    public virtual List<ProductMachine> ProductMachines { get; set; } = new List<ProductMachine>();
    public virtual List<Requirement> Requirements { get; set; } = new List<Requirement>();
}

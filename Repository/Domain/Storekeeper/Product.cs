using BusinessLogic.Domain.Worker;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLogic.Domain.Storekeeper;

public class Product
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string ProductNumber { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [ForeignKey("Storekeeper")]
    public int StorekeeperId { get; set; }

    public virtual Storekeeper? Storekeeper { get; set; }
    public virtual List<ProductionProduct> ProductionProducts { get; set; } = new List<ProductionProduct>();
    public virtual List<ProductMachine> ProductMachines { get; set; } = new List<ProductMachine>();
    public virtual List<Requirement> Requirements { get; set; } = new List<Requirement>();
}

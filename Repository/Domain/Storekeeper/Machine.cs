using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Storekeeper;

public class Machine
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string SerialNumber { get; set; } = string.Empty;

    public int Status { get; set; }

    public int Material { get; set; }

    [ForeignKey("Storekeeper")]
    public int StorekeeperId { get; set; }

    public virtual Storekeeper? Storekeeper { get; set; }
    public virtual ICollection<ProductMachine> ProductMachines { get; set; } = new List<ProductMachine>();
    public virtual ICollection<MachineProduction> MachineProductions { get; set; } = new List<MachineProduction>();
}

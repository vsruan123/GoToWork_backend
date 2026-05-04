using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Storekeeper;

public class Machine
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string SerialNumber { get; set; } = string.Empty;

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime DateCreation { get; set; }

    public int Status { get; set; }

    public int Material { get; set; }

    [ForeignKey("Storekeeper")]
    public int StorekeeperId { get; set; }

    public virtual Storekeeper? Storekeeper { get; set; }
    public virtual List<ProductMachine> ProductMachines { get; set; } = new List<ProductMachine>();
    public virtual List<MachineProduction> MachineProduction { get; set; } = new List<MachineProduction>();
}

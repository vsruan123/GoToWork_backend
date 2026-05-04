using Repository.Domain.Storekeeper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Worker;

public class Production
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string ProductionNumber { get; set; } = string.Empty;

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime DateCreation { get; set; }

    public DateTime DateStart { get; set; }

    public DateTime? DateEnd { get; set; }

    [ForeignKey("Worker")]
    public int WorkerId { get; set; }

    public virtual Worker? Worker { get; set; }
    public virtual List<StepExecution> StepExecutions { get; set; } = new List<StepExecution>();
    public virtual List<ProductionProduct> ProductionProducts { get; set; } = new List<ProductionProduct>();
    public virtual List<ProductionWorkpiece> ProductionWorkpieces { get; set; } = new List<ProductionWorkpiece>();
    public virtual List<MachineProduction> MachineProduction { get; set; } = new List<MachineProduction>();
}
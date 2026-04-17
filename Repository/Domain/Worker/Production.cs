using Repository.Domain.Storekeeper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Worker;

public class Production
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string ProductionNumber { get; set; } = string.Empty;

    public TimeSpan PlannedDuration { get; set; }

    public DateTime DateStart { get; set; }

    public DateTime? DateEnd { get; set; }

    [ForeignKey("Worker")]
    public int WorkerId { get; set; }

    public virtual Worker? Worker { get; set; }
    public virtual ICollection<StepExecution> StepExecutions { get; set; } = new List<StepExecution>();
    public virtual ICollection<ProductionProduct> ProductionProducts { get; set; } = new List<ProductionProduct>();
    public virtual ICollection<ProductionWorkpiece> ProductionWorkpieces { get; set; } = new List<ProductionWorkpiece>();
    public virtual ICollection<MachineProduction> MachineProductions { get; set; } = new List<MachineProduction>();
}
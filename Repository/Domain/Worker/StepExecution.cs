using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Worker;

public class StepExecution
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public TimeSpan PlannedDuraion { get; set; }

    public DateTime DateStart { get; set; }

    public DateTime? DateEnd { get; set; }

    [ForeignKey("Worker")]
    public int WorkerId { get; set; }

    [ForeignKey("Production")]
    public int ProductionId { get; set; }

    public virtual Worker? Worker { get; set; }
    public virtual Production? Production { get; set; }
}

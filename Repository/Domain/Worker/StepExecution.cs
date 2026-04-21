using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLogic.Domain.Worker;

public class StepExecution
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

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

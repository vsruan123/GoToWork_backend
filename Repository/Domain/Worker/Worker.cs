using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLogic.Domain.Worker;

public class Worker
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string FIO { get; set; } = string.Empty;

    [Required]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public bool IsDelete { get; set; }

    public virtual List<StepExecution> StepExecutions { get; set; } = new List<StepExecution>();
    public virtual List<Workpiece> Workpieces { get; set; } = new List<Workpiece>();
    public virtual List<Production> Productions { get; set; } = new List<Production>();
}

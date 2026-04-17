using System.ComponentModel.DataAnnotations;

namespace Repository.Domain.Worker;

public class Worker
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string FIO { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public bool IsDelete { get; set; }

    public virtual ICollection<StepExecution> StepExecutions { get; set; } = new List<StepExecution>();
    public virtual ICollection<Workpiece> Workpieces { get; set; } = new List<Workpiece>();
    public virtual ICollection<Production> Productions { get; set; } = new List<Production>();
}

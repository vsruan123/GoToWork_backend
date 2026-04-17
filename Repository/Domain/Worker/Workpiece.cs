using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Worker;

public class Workpiece
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int Material { get; set; }

    [ForeignKey("Worker")]
    public int WorkerId { get; set; }

    public virtual Worker? Worker { get; set; }
    public virtual ICollection<ProductionWorkpiece> ProductionWorkpieces { get; set; } = new List<ProductionWorkpiece>();
}
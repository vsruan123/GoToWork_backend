using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLogic.Domain.Worker;

public class Workpiece
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public int Material { get; set; }

    [ForeignKey("Worker")]
    public int WorkerId { get; set; }

    public virtual Worker? Worker { get; set; }
    public virtual List<ProductionWorkpiece> ProductionWorkpieces { get; set; } = new List<ProductionWorkpiece>();
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLogic.Domain.Worker;

public class ProductionWorkpiece
{
    [ForeignKey("Production")]
    public int ProductionId { get; set; }

    [ForeignKey("Workpiece")]
    public int WorkpieceId { get; set; }

    [Required]
    public int Count { get; set; }

    public virtual Production? Production { get; set; }
    public virtual Workpiece? Workpiece { get; set; }
}

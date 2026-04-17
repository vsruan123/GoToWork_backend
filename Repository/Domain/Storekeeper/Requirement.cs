using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository.Domain.Storekeeper;

public class Requirement
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public int TypeExecution { get; set; }

    [ForeignKey("Storekeeper")]
    public int StorekeeperId { get; set; }

    [ForeignKey("Product")]
    public int ProductId { get; set; }

    public virtual Storekeeper? Storekeeper { get; set; }
    public virtual Product? Product { get; set; }
}

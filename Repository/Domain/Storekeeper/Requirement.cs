using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLogic.Domain.Storekeeper;

public class Requirement
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int TypeExecution { get; set; }
    public DateTime DateAccepted { get; set; }

    [ForeignKey("Storekeeper")]
    public int StorekeeperId { get; set; }

    [ForeignKey("Product")]
    public int ProductId { get; set; }

    public Storekeeper Storekeeper { get; set; }
    public Product Product { get; set; }
}

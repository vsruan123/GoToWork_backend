using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLogic.Domain.Storekeeper;

public class Storekeeper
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

    public virtual List<Machine> Machines { get; set; } = new List<Machine>();
    public virtual List<Product> Products { get; set; } = new List<Product>();
    public virtual List<Requirement> Requirements { get; set; } = new List<Requirement>();
}

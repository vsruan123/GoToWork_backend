using System.ComponentModel.DataAnnotations;

namespace Repository.Domain.Storekeeper;

public class Storekeeper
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

    public virtual ICollection<Machine> Machines { get; set; } = new List<Machine>();
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    public virtual ICollection<Requirement> Requirements { get; set; } = new List<Requirement>();
}

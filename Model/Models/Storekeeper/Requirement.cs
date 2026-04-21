using Model.Enum;

namespace Model.Models.Storekeeper;

public class Requirement
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TypeExecution TypeExecution { get; set; }
    public DateTime DateAccepted { get; set; }
    public int StorekeeperId { get; set; }
    public int ProductId { get; set; }
}

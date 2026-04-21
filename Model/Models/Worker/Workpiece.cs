using Model.Enum;

namespace Model.Models.Worker;

public class Workpiece
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public MaterialType Material { get; set; }
    public int WorkerId { get; set; }
}

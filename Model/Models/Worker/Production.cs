namespace Model.Models.Worker;

public class Production
{
    public int Id { get; set; }
    public string ProductionNumber { get; set; } = string.Empty;
    public TimeSpan PlannedDuration { get; set; }
    public DateTime DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public int WorkerId { get; set; }
    public List<ProductionWorkpiece> Workpieces { get; set; } = [];
}

namespace API.RequestModels;

public class CreateProductionRequest
{
	public string? ProductionNumber { get; set; }

	public string? Description { get; set; }

	public int WorkerId { get; set; }

    public DateTime DateStart { get; set; }

    public DateTime? DateEnd { get; set; }
}
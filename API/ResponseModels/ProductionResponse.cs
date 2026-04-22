namespace API.ResponseModels;

public class ProductionResponse
{
	public int Id { get; set; }

	public string? ProductionNumber { get; set; }

	public string? Description { get; set; }

	public int WorkerId { get; set; }

    public DateTime DateStart { get; set; }

    public DateTime? DateEnd { get; set; }
}
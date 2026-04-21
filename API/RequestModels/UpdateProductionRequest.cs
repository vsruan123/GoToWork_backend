namespace API.RequestModels;

public class UpdateProductionRequest
{
	public int Id { get; set; }

	public string? ProductionNumber { get; set; }

	public string? Description { get; set; }
}
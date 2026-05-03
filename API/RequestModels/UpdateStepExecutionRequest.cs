namespace API.RequestModels;

public class UpdateStepExecutionRequest
{
	public int Id { get; set; }

	public string? Name { get; set; }

	public string? Description { get; set; }

	public int WorkerId { get; set; }

    public int ProductionId { get; set; }

    public DateTime DateStart { get; set; }

    public DateTime? DateEnd { get; set; }
}
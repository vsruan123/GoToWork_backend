namespace API.RequestModels;

public class UpdateStepExecutionRequest
{
	public int Id { get; set; }

	public string? Name { get; set; }

	public string? Description { get; set; }
}
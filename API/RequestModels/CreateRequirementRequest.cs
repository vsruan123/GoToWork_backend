namespace API.RequestModels;

public class CreateRequirementRequest
{
	public string? Title { get; set; }

	public string? Description { get; set; }

	public string? TypeExecution { get; set; }

	public int StorekeeperId { get; set; }

	public int ProductId { get; set; }
}
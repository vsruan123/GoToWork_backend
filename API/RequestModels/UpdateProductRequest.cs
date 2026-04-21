namespace API.RequestModels;

public class UpdateProductRequest
{
	public int Id { get; set; }

	public string? Name { get; set; }

	public string? ProductNumber { get; set; }

	public string? Description { get; set; }

	public int StorekeeperId { get; set; }

	public UpdateProductMachineRequest[]? Machines { get; set; } 
}
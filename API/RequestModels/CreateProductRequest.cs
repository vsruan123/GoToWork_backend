namespace API.RequestModels;

public class CreateProductRequest
{
	public string? Name { get; set; }

	public string? ProductNumber { get; set; }

	public string? Description { get; set; }

	public int StorekeeperId { get; set; }

	public CreateProductMachineRequest[]? Machines { get; set; } 
}
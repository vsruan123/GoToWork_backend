namespace API.ResponseModels;

public class ProductResponse
{
	public int Id { get; set; }

	public string? Name { get; set; }

	public string? ProductNumber { get; set; }

	public string? Description { get; set; }

	public int StorekeeperId { get; set; }

	public ProductMachineResponse[]? Machines { get; set; } 

	public ProductionProductResponse[]? Productions { get; set; }
}
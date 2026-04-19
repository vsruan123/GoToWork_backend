namespace API.RequestModels;

public class UpdateProductRequest
{
	public short? Id { get; set; }

	public string? Name { get; set; }

	public string? ProductNumber { get; set; }

	public string? Description { get; set; }

	public short? StorekeeperId { get; set; }
}
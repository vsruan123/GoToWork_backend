namespace API.RequestModels;

public class UpdateMachineRequest
{
	public int Id { get; set; }

	public string? SerialNumber { get; set; }

	public string? Status { get; set; }

	public string? Material { get; set; }

	public int StorekeeperId { get; set; }
}
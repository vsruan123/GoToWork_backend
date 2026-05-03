namespace API.RequestModels;

public class CreateMachineRequest
{
	public string? SerialNumber { get; set; }

	public string? Status { get; set; }

	public string? Material { get; set; }

	public int StorekeeperId { get; set; }
}
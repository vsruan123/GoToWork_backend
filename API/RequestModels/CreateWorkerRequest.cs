namespace API.RequestModels;

public class CreateWorkerRequest
{
	public string? Login { get; set; }

	public string? Email { get; set; }

	public string? Password { get; set; }
}
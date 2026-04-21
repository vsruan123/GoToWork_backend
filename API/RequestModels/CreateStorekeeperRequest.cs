namespace API.RequestModels;

public class CreateStorekeeperRequest
{
	public string? Login { get; set; }

	public string? Fio { get; set; }

	public string? Email { get; set; }

	public string? Password { get; set; }
}
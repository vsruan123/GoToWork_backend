namespace API.RequestModels;

public class UpdateStorekeeperRequest
{
	public int Id { get; set; }

	public string? Fio { get; set; }

	public string? Login { get; set; }

	public string? Email { get; set; }

	public string? Password { get; set; }
}
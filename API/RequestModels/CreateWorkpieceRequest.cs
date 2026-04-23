namespace API.RequestModels;

public class CreateWorkpieceRequest
{
	public string? Name { get; set; }

	public string? Material { get; set; }

	public int WorkerId { get; set; }
}
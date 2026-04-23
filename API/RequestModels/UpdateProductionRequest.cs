namespace API.RequestModels;

public class UpdateProductionRequest
{
	public int Id { get; set; }

	public string? ProductionNumber { get; set; }

	public int WorkerId { get; set; }

    public DateTime DateStart { get; set; }

    public DateTime? DateEnd { get; set; }

    public UpdateProductionWorkpieceRequest[]? Workpieces { get; set; }

}
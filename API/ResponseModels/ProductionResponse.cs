namespace API.ResponseModels;

public class ProductionResponse
{
	public int Id { get; set; }

	public string? ProductionNumber { get; set; }

	public int WorkerId { get; set; }

    public DateTime DateStart { get; set; }

    public DateTime? DateEnd { get; set; }

	public ProductionProductResponse[]? Products { get; set; }
	public ProductionWorkpieceResponse[]? Workpieces { get; set; }
}
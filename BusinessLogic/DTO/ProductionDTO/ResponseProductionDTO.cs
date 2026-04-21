using BusinessLogic.DTO.ProductionWorkpieceDTO;

namespace BusinessLogic.DTO.ProductionDTO;

public class ResponseProductionDTO
{
    public int Id { get; set; }
    public string ProductionNumber { get; set; } = string.Empty;
    public TimeSpan PlannedDuration { get; set; }
    public DateTime DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public int WorkerId { get; set; }
    public List<ResponseProductionWorkpieceDTO> Workpieces { get; set; } = [];

    public ResponseProductionDTO(RepositoryProductionDTO production)
    {
        Id = production.Id;
        ProductionNumber = production.ProductionNumber;
        PlannedDuration = production.PlannedDuration;
        DateStart = production.DateStart;
        DateEnd = production.DateEnd;
        WorkerId = production.WorkerId;
        Workpieces = [.. production.Workpieces.Select(x => new ResponseProductionWorkpieceDTO(x))];
    }
}

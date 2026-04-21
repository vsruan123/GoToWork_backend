using BusinessLogic.DTO.ProductionWorkpieceDTO;
using Model.Models.Worker;

namespace BusinessLogic.DTO.ProductionDTO;

public class CreateProductionDTO
{
    public string ProductionNumber { get; set; } = string.Empty;
    public TimeSpan PlannedDuration { get; set; }
    public DateTime DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public int WorkerId { get; set; }
    public List<CreateProductionWorkpieceDTO> Workpieces { get; set; } = [];

    public Production ConvertToProduction()
    {
        return new Production
        {
            ProductionNumber = ProductionNumber,
            PlannedDuration = PlannedDuration,
            DateStart = DateStart,
            DateEnd = DateEnd,
            WorkerId = WorkerId,
            Workpieces = [.. Workpieces.Select(x => x.ConvertToProductionWorkpiece())]
        };
    }
}

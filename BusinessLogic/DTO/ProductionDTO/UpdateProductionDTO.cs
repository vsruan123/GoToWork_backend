using BusinessLogic.DTO.ProductionWorkpieceDTO;
using Model.Models.Worker;

namespace BusinessLogic.DTO.ProductionDTO;

public class UpdateProductionDTO
{
    public int Id { get; set; }
    public string ProductionNumber { get; set; } = string.Empty;
    public DateTime DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public int WorkerId { get; set; }
    public List<UpdateProductionWorkpieceDTO> Workpieces { get; set; } = [];

    public Production ConvertToProduction()
    {
        return new Production
        {
            Id = Id,
            ProductionNumber = ProductionNumber,
            DateStart = DateStart,
            DateEnd = DateEnd,
            WorkerId = WorkerId,
            Workpieces = [.. Workpieces.Select(x => x.ConvertToProductionWorkpiece())]
        };
    }
}

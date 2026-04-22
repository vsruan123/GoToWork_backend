using BusinessLogic.DTO.ProductionProductDTO;
using BusinessLogic.DTO.ProductionWorkpieceDTO;
using Model.Enum;
using Model.Models.Worker;

namespace BusinessLogic.DTO.ProductionDTO;

public class RepositoryProductionDTO
{
    public int Id { get; set; }
    public string ProductionNumber { get; set; } = string.Empty;
    public DateTime DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public int WorkerId { get; set; }
    public List<RepositoryProductionWorkpieceDTO> Workpieces { get; set; } = [];
    public List<RepositoryProductionProductDTO> Products { get; set; } = [];

    public RepositoryProductionDTO() {
    
    }

    public RepositoryProductionDTO(Production production)
    {
        Id = production.Id;
        ProductionNumber = production.ProductionNumber;
        DateStart = production.DateStart;
        DateEnd = production.DateEnd;
        WorkerId = production.WorkerId;
        Workpieces = [.. production.Workpieces.Select(x => new RepositoryProductionWorkpieceDTO(x))];
    }
}

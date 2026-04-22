using BusinessLogic.DTO.WorkpieceDTO;
using Model.Enum;
using Model.Models.Worker;

namespace BusinessLogic.DTO.ProductionWorkpieceDTO;

public class RepositoryProductionWorkpieceDTO
{
    public int ProductionId { get; set; }
    public int WorkpieceId { get; set; }
    public int Count { get; set; }
    public RepositoryWorkpieceDTO Workpiece { get; set; }

    public RepositoryProductionWorkpieceDTO() {
    
    }

    public RepositoryProductionWorkpieceDTO(ProductionWorkpiece productionWorkpiece)
    {
        ProductionId = productionWorkpiece.ProductionId;
        WorkpieceId = productionWorkpiece.WorkpieceId;
        Count = productionWorkpiece.Count;

    }
}

using BusinessLogic.DTO.WorkpieceDTO;
using Model.Models.Worker;

namespace BusinessLogic.DTO.ProductionWorkpieceDTO;

public class ResponseProductionWorkpieceDTO
{
    public int ProductionId { get; set; }
    public int WorkpieceId { get; set; }
    public int Count { get; set; }
    public ResponseWorkpieceDTO Workpiece { get; set; }

    public ResponseProductionWorkpieceDTO(RepositoryProductionWorkpieceDTO productionWorkpiece)
    {
        ProductionId = productionWorkpiece.ProductionId;
        WorkpieceId = productionWorkpiece.WorkpieceId;
        Count = productionWorkpiece.Count;
        Workpiece = new ResponseWorkpieceDTO(productionWorkpiece.Workpiece);
    }
}

using Model.Enum;
using Model.Models.Worker;

namespace BusinessLogic.DTO.ProductionWorkpieceDTO;

public class CreateProductionWorkpieceDTO
{
    public int WorkpieceId { get; set; }
    public int Count { get; set; }

    public ProductionWorkpiece ConvertToProductionWorkpiece()
    {
        return new ProductionWorkpiece
        {
            WorkpieceId = WorkpieceId,
            Count = Count
        };
    }
}

using Model.Models.Worker;

namespace BusinessLogic.DTO.ProductionWorkpieceDTO;

public class UpdateProductionWorkpieceDTO
{
    public int ProductionId { get; set; }
    public int WorkpieceId { get; set; }
    public int Count { get; set; }


    public ProductionWorkpiece ConvertToProductionWorkpiece()
    {
        return new ProductionWorkpiece
        {
            ProductionId = ProductionId,
            WorkpieceId = WorkpieceId,
            Count = Count
        };
    }
}

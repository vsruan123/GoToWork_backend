using Model.Models;

namespace BusinessLogic.DTO.ProductionProductDTO;

public class UpdateProductionProductDTO
{
    public int ProductionId { get; set; }
    public int ProductId { get; set; }

    public ProductionProduct ConvertToProductionProduct()
    {
        return new ProductionProduct
        {
            ProductionId = ProductionId,
            ProductId = ProductId
        };
    }
}

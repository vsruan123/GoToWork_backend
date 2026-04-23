using Model.Models;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.ProductionProductDTO;

public class CreateProductionProductDTO
{
    public int ProductId { get; set; }

    public ProductionProduct ConvertToProductionProduct()
    {
        return new ProductionProduct
        {
            ProductId = ProductId
        };
    }
}

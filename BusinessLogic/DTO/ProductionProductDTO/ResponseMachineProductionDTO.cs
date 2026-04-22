using BusinessLogic.DTO.ProductDTO;

namespace BusinessLogic.DTO.ProductionProductDTO;

public class ResponseProductionProductDTO
{
    public int ProductionId { get; set; }
    public int ProductId { get; set; }
    public ResponseProductDTO Product { get; set; }

    public ResponseProductionProductDTO(RepositoryProductionProductDTO productMachine)
    {
        ProductionId = productMachine.ProductionId;
        ProductId = productMachine.ProductId;
        Product = new ResponseProductDTO(productMachine.Product);
    }

}

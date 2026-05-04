using BusinessLogic.DTO.ProductDTO;
using BusinessLogic.DTO.ProductionDTO;

namespace BusinessLogic.DTO.ProductionProductDTO;

public class ResponseProductionProductDTO
{
    public int ProductionId { get; set; }
    public int ProductId { get; set; }
    public ResponseProductDTO Product { get; set; }
    public ResponseProductionDTO Production { get; set; }


    public ResponseProductionProductDTO(RepositoryProductionProductDTO productMachine)
    {
        ProductionId = productMachine.ProductionId;
        ProductId = productMachine.ProductId;
    }

}

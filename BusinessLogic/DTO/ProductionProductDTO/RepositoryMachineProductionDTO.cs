using BusinessLogic.DTO.ProductDTO;
using Model.Enum;
using Model.Models;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.ProductionProductDTO;

public class RepositoryProductionProductDTO
{
    public int ProductionId { get; set; }
    public int ProductId { get; set; }
    public RepositoryProductDTO Product { get; set; }
    //public RepositoryProductDTO Product { get; set; }
    //public RepositoryMachineDTO Machine { get; set; }

    public RepositoryProductionProductDTO() { }

    public RepositoryProductionProductDTO(ProductionProduct productMachine)
    {
        ProductionId = productMachine.ProductionId;
        ProductId = productMachine.ProductId;
    }

}

using BusinessLogic.DTO.StorekeeperDTO;
using Model.Enum;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class RepositoryProductMachineDTO
{
    public int ProductId { get; set; }
    public int MachineId { get; set; }
    //public RepositoryProductDTO Product { get; set; }
    //public RepositoryMachineDTO Machine { get; set; }

    public RepositoryProductMachineDTO() { }

    public RepositoryProductMachineDTO(ProductMachine productMachine)
    {
        ProductId = productMachine.ProductId;
        MachineId = productMachine.MachineId;
    }

}

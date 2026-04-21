using BusinessLogic.DTO.StorekeeperDTO;
using Model.Enum;
using Model.Models.Storekeeper;
using Model.Models.Worker;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class ResponseProductMachineDTO
{
    public int ProductId { get; set; }
    public int MachineId { get; set; }
    //public RepositoryProductDTO Product { get; set; }
    //public RepositoryMachineDTO Machine { get; set; }

    public ResponseProductMachineDTO(RepositoryProductMachineDTO productMachine)
    {
        ProductId = productMachine.ProductId;
        MachineId = productMachine.MachineId;
    }

}

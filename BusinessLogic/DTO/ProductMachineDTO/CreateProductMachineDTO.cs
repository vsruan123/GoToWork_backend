using Model.Enum;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class CreateProductMachineDTO
{
    public int MachineId { get; set; }

    public ProductMachine ConvertToProductMachine()
    {
        return new ProductMachine
        {
            MachineId = MachineId
        };
    }
}

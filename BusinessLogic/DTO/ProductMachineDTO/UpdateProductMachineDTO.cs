using Model.Enum;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class UpdateProductMachineDTO
{
    public int ProductId { get; set; }
    public int MachineId { get; set; }

    public ProductMachine ConvertToProductMachine()
    {
        return new ProductMachine
        {
            ProductId = ProductId,
            MachineId = MachineId
        };
    }
}

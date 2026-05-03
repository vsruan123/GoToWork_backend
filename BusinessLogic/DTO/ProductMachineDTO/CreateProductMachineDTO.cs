using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.ProductMachineDTO;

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

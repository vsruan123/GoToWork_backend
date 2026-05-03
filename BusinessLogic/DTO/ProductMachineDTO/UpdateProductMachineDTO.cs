using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.ProductMachineDTO;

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

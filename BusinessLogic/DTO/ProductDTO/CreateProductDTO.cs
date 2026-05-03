using BusinessLogic.DTO.ProductMachineDTO;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.ProductDTO;

public class CreateProductDTO
{
    public string Name { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StorekeeperId { get; set; }
    public List<CreateProductMachineDTO> Machines { get; set; } = [];
    public Product ConvertToProduct()
    {
        return new Product
        {
            Name = Name,
            ProductNumber = ProductNumber,
            Description = Description,
            StorekeeperId = StorekeeperId,
            Machines = [.. Machines.Select(x => x.ConvertToProductMachine())]
        };
    }
}

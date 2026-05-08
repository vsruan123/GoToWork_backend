using BusinessLogic.DTO.ProductMachineDTO;
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.ProductDTO;

public class UpdateProductDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StorekeeperId { get; set; }
    public List<UpdateProductMachineDTO> Machines { get; set; } = [];

    public Product ConvertToProduct()
    {
        return new Product
        {
            Id = Id,
            Name = Name,
            ProductNumber = ProductNumber,
            Description = Description,
            StorekeeperId = StorekeeperId,
            Machines = [.. Machines.Select(x => x.ConvertToProductMachine())]
        };
    }
}
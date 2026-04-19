using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class UpdateProductDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StorekeeperId { get; set; }
    //public List<UpdateMachineProductDTO> Machines { get; set; } = [];

    public Product ConvertToProduct()
    {
        return new Product
        {
            Id = Id,
            Name = Name,
            ProductNumber = ProductNumber,
            Description = Description,
            StorekeeperId = StorekeeperId
        };
    }
}
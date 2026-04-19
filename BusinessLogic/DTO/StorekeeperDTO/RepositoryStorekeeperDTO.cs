
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class RepositoryStorekeeperDTO
{
    public int Id { get; set; }
    public string FIO { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsDelete { get; set; }

    public RepositoryStorekeeperDTO() { }

    public RepositoryStorekeeperDTO(Storekeeper storekeeper)
    {
        Id = storekeeper.Id;
        FIO = storekeeper.FIO;
        Login = storekeeper.Login;
        Password = storekeeper.Password;
        Email = storekeeper.Email;
        IsDelete = storekeeper.IsDelete;
    }

    //public RepositoryStorekeeperDTO(Storekeeper storekeeper, int productCount, int machineCount) : this(storekeeper)
    //{
    //    ProductCount = productCount;
    //    MachineCount = machineCount;
    //}
}

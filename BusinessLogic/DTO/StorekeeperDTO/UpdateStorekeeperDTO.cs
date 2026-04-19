
using Model.Models.Storekeeper;

namespace BusinessLogic.DTO.StorekeeperDTO;

public class UpdateStorekeeperDTO
{
    public int Id { get; set; }
    public string FIO { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsDelete { get; set; }

    public Storekeeper ConvertToStorekeeper()
    {
        return new Storekeeper
        {
            Id = Id,
            FIO = FIO,
            Login = Login,
            Password = Password,
            Email = Email,
            IsDelete = IsDelete
        };
    }
}

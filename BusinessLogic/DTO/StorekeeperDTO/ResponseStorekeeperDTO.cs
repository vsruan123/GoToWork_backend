namespace BusinessLogic.DTO.StorekeeperDTO;

public class ResponseStorekeeperDTO
{
    public int Id { get; set; }
    public string FIO { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsDelete { get; set; }

    public ResponseStorekeeperDTO(RepositoryStorekeeperDTO storekeeper)
    {
        Id = storekeeper.Id;
        FIO = storekeeper.FIO;
        Login = storekeeper.Login;
        Email = storekeeper.Email;
        IsDelete = storekeeper.IsDelete;
    }
}

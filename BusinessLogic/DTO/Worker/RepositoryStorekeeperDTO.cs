using Model.Models.Worker;

namespace BusinessLogic.DTO.WorkerDTO;

public class RepositoryWorkerDTO
{
    public int Id { get; set; }
    public string FIO { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsDelete { get; set; }

    public RepositoryWorkerDTO() { }

    public RepositoryWorkerDTO(Worker Worker)
    {
        Id = Worker.Id;
        FIO = Worker.FIO;
        Login = Worker.Login;
        Password = Worker.Password;
        Email = Worker.Email;
        IsDelete = Worker.IsDelete;
    }
}

using Model.Models.Worker;

namespace BusinessLogic.DTO.WorkerDTO;

public class UpdateWorkerDTO
{
    public int Id { get; set; }
    public string FIO { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsDelete { get; set; }

    public Worker ConvertToWorker()
    {
        return new Worker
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

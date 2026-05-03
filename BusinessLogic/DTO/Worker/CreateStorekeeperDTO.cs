
using Model.Models.Worker;

namespace BusinessLogic.DTO.WorkerDTO;

public class CreateWorkerDTO
{
    public string FIO { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public Worker ConvertToWorker()
    {
        return new Worker
        {
            FIO = FIO,
            Login = Login,
            Password = Password,
            Email = Email,
            IsDelete = false,
        };
    }
}

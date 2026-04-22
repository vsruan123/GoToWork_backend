namespace BusinessLogic.DTO.WorkerDTO;

public class ResponseWorkerDTO
{
    public int Id { get; set; }
    public string FIO { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsDelete { get; set; }

    public ResponseWorkerDTO(RepositoryWorkerDTO Worker)
    {
        Id = Worker.Id;
        FIO = Worker.FIO;
        Login = Worker.Login;
        Email = Worker.Email;
        IsDelete = Worker.IsDelete;
    }
}

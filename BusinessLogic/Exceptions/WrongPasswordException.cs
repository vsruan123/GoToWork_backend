namespace BusinessLogic.Exceptions;

public class WrongPasswordException<T> : Exception
    where T : class
{
    public WrongPasswordException() : base(ErrorMessage()) { }

    private static string ErrorMessage()
    {
        string className = typeof(T).Name;
        return $"неверный пароль {className}";
    }

}

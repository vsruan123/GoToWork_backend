namespace BusinessLogic.Exceprions;

public class NoNessesaryParameterException : Exception
{
    public NoNessesaryParameterException() : base(ErrorMessage()) { }

    private static string ErrorMessage()
    {
        return $"нет необходимых параметров";
    }
}

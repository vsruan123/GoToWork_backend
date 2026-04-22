namespace BusinessLogic.Exceprions;

public class ElementNotValidException<T> : Exception
    where T : class
{
    public ElementNotValidException(string message) : base(ErrorMessage(message)) { }

    private static string ErrorMessage(string message)
    {
        string className = typeof(T).Name;
        return $"элемент {className} не прошел валидацию {message}";
    }
}

namespace BusinessLogic.Exceptions;

public class NullEmenemtException<T> : Exception
    where T : class
{
    public NullEmenemtException() : base(ErrorMessage()) { }

    private static string ErrorMessage()
    {
        string className = typeof(T).Name;
        return $"элемент {className} является пустым";
    }
}

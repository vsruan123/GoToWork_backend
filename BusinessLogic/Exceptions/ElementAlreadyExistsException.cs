namespace BusinessLogic.Exceptions;

public class ElementAlreadyExistsException<T> : Exception
    where T : class
{
    public ElementAlreadyExistsException() : base(ErrorMessage()) { }

    private static string ErrorMessage()
    {
        string className = typeof(T).Name;
        return $"элемент {className} уже существует";
    }
}

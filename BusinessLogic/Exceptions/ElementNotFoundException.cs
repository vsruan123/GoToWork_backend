namespace BusinessLogic.Exceptions;

public class ElementNotFoundException<T> : Exception
    where T : class
{
    public ElementNotFoundException() : base(ErrorMessage()) { }
    private static string ErrorMessage()
    {
        string className = typeof(T).Name;
        return $"элемент {className} не найден";
    }
}

namespace BusinessLogic.Exceptions;

public class ElementAlreadyDeleteException<T> : Exception
    where T : class
{
    public ElementAlreadyDeleteException() : base(ErrorMessage()) { }

    private static string ErrorMessage()
    {
        string className = typeof(T).Name;
        return $"элемент уже удален {className}";
    }
}


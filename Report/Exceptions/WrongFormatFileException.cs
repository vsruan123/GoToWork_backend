namespace Report.Exceptions;

public class WrongFormatFileException : Exception
{
    public WrongFormatFileException() : base("Данный формат не существует") { }
}

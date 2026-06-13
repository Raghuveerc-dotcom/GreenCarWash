namespace GreenCarWash.Exceptions;

// 404 Not Found — resource doesn't exist
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with id '{key}' was not found.") { }
}

// 400 Bad Request — invalid input
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}

// 409 Conflict — duplicate data
public class DuplicateException : Exception
{
    public DuplicateException(string message) : base(message) { }
}

// 422 Unprocessable — valid input but violates business rule
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

// 403 Forbidden — authenticated but not allowed
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}

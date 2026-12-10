namespace StrongHub.Models;

/// <summary>
/// Thrown when the data typed by the user is not valid.
/// The message can be shown directly to the user.
/// </summary>
public class ValidationException : Exception
{
    /// <summary>Creates the exception with a message.</summary>
    public ValidationException(string message) : base(message)
    {
    }
}

/// <summary>
/// Thrown when a JSON file cannot be read or written, or a record is missing.
/// </summary>
public class DataAccessException : Exception
{
    /// <summary>Creates the exception with a message.</summary>
    public DataAccessException(string message) : base(message)
    {
    }

    /// <summary>Creates the exception with a message and the original error.</summary>
    public DataAccessException(string message, Exception inner) : base(message, inner)
    {
    }
}

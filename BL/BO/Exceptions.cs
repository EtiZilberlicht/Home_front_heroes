namespace BO;

/// <summary>
/// An exception that is thrown when an item does not exist
/// </summary>
[Serializable]
public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string? message) : base(message) { }
    public BlDoesNotExistException(string message, Exception innerException)
                : base(message, innerException) { }
}

/// <summary>
/// An exception that is thrown when a property is null
/// </summary>
[Serializable]
public class BlNullPropertyException : Exception
{
    public BlNullPropertyException(string? message) : base(message) { }
}

/// <summary>
/// An exception that is thrown when an item already exists
/// </summary>
[Serializable]
public class BlAlreadyExistsException : Exception
{
    public BlAlreadyExistsException(string? message) : base(message) { }
    public BlAlreadyExistsException(string message, Exception innerException)
                : base(message, innerException) { }
}

/// <summary>
/// An exception that is thrown when an item cannot be deleted
/// </summary>
[Serializable]
public class BlDeletionImpossible : Exception
{
    public BlDeletionImpossible(string? message) : base(message) { }
    public BlDeletionImpossible(string message, Exception innerException)
                : base(message, innerException) { }
}

/// <summary>
/// An exception that is thrown when a wrong input is given
/// </summary>
[Serializable]
public class BlWrongInputException : Exception
{
    public BlWrongInputException(string? message) : base(message) { }
    public BlWrongInputException(string message, Exception innerException)
                : base(message, innerException) { }
}
/// <summary>
/// An exception that is thrown when a file cannot be loaded or created
/// </summary>
[Serializable]
public class BlXMLFileLoadCreateException : Exception
{
    public BlXMLFileLoadCreateException(string? message) : base(message) { }
    public BlXMLFileLoadCreateException(string message, Exception innerException)
                : base(message, innerException) { }
}
/// <summary>
/// An exception that is thrown when a user is not authorized
/// </summary>
[Serializable]
public class BlNotAuthorized : Exception
{
    public BlNotAuthorized(string? message) : base(message) { }
}

/// <summary>
/// An exception that is thrown when a the simulator is running
/// </summary>
[Serializable]
public class BLTemporaryNotAvailableException : Exception
{
    public BLTemporaryNotAvailableException(string? message) : base(message) { }
}

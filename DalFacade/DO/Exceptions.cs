namespace DO;

/// <summary>
/// An exception that is thrown when an item does not exist
/// </summary>
[Serializable]
public class DalDoesNotExistException : Exception
{
    public DalDoesNotExistException(string? message) : base(message) { }
}

/// <summary>
/// An exception that is thrown when an item already exists
/// </summary>
[Serializable]
public class DalAlreadyExistsException : Exception
{
    public DalAlreadyExistsException(string? message) : base(message) { }
}

/// <summary>
/// An exception that is thrown when an item cannot be deleted
/// </summary>
[Serializable]
public class DalDeletionImpossible : Exception
{
    public DalDeletionImpossible(string? message) : base(message) { }
}

/// <summary>
/// An exception that is thrown when a wrong input is given
/// </summary>
[Serializable]
public class WrongInputException : Exception
{
    public WrongInputException(string? message) : base(message) { }
}
/// <summary>
/// An exception that is thrown when a file cannot be loaded or created
/// </summary>
[Serializable]
public class DalXMLFileLoadCreateException : Exception
{
    public DalXMLFileLoadCreateException(string? message) : base(message) { }
}







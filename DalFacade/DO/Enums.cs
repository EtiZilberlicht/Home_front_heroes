namespace DO;

/// <summary>
/// The type of help needed
/// </summary>
public enum CallType
{
    Babysitting,
    Cleaning,
    Cooking,
    GroceryShopping,
    Ironing,
    Laundry,
    Transportation
}

/// <summary>
/// The type of ironing needed for the description
/// </summary>
public enum IronType
{
    shirts,
    pants,
    beddings
}

/// <summary>
/// The type of shopping needed for the description
/// </summary>
public enum ShoppingType
{
    Limited,
    Extensive
}

/// <summary>
/// The type of cooking needed for the description
/// </summary>
public enum CookingType
{
    breakfast,
    lunch,
    dinner
}

/// <summary>
/// The type of cleaning needed for the description
/// </summary>
public enum TransportationType
{
    School,
    Class
}

/// <summary>
/// The role of the volunteer
/// </summary>
public enum Role
{
    Volunteer,
    Manager
}

/// <summary>
/// The type of distance between the volunteer and the call
/// </summary>
public enum DistanceType
{
    Air,
    Walking,
    Driving
}

/// <summary>
/// The way the assignment ended
/// </summary>
public enum AssignmentEnd
{
    Completed,
    SelfCanceled,
    ManagerCanceled,
    ExpiredCanceled
}

/// <summary>
/// The main menu options
/// </summary>
public enum Menu
{
    Exit,
    SubMenuVolunteer,
    SubMenuCall,
    SubMenuAssignment,
    Initialization,
    PrintAll,
    SubMenuConfig,
    ResetAll
}

/// <summary>
/// The menu for the entities
/// </summary>
public enum CRUD
{
    Exit,
    Create,
    Read,
    ReadAll,
    Update,
    Delete,
    DeleteAll
}

/// <summary>
/// The configuration menu
/// </summary>
public enum ConMenu
{
    Exit,
    MinutesPromote,
    HoursPromote,
    DaysPromote,
    MonthPromote,
    YearPromote,
    Clock,
    NewConfig,
    ShowConfig,
    Reset
}
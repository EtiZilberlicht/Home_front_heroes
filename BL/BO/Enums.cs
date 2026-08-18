using Helpers;

namespace BO;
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
    Transportation,
    None
}

/// <summary>
/// The status of the call
/// </summary>
public enum CallStatus
{
    Open,
    InHandling,
    InHandlingAtRisk,
    OpenAtRisk,
    Closed,//completed 
    Expired,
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
/// The properties of a volunteer
/// </summary>
public enum VolunteerInListProp
{       
    Id,
    FullName,
    HandledCalls,
    CancelledCalls,
    ExpiredCallsByVol,
    CurrentCallId,
    CallType,
}

public enum CallInListProp
{
    AssignmentId,
    CallId,
    CallType,
    Open,
    TimeLeft,
    LastVolunteer,
    TotalTime,
    CallStatus,
    TotalAssignments,
    None
}
public enum ClosedCallInListProp
{
    Id,
    CallType,
    FullAdress,
    OpenTime,
    StartTime,
    EndTime,
    AssignmentEnd,
}

public enum OpenCallInListProp
{
    CallId,
    CallType,
    OpenTime, 
    MaxEnd, 
    Distance 
}

public enum TimeUnits
{
    Minute,
    Hour,
    Day,
    Month,
    Year
}
public enum MainMenu
{
    Exit,
    Volunteer,
    Call,
    Admin
}
public enum  VolunteerMenu
{
    Exit,
    Login,
    RequestVolunteerList,
    VolunteerDetails,
    UpdateVolunteer,
    DeleteVolunteer,
    AddVolunteer
}
public enum CallMenu
{
    Exit,
    QuantityByStatus,
    CallsList,
    CallDetails,
    UpdateCall,
    DeleteCall,
    AddCall,
    ClosedCallsInList,
    OpenCallsInList,
    CloseCall,
    CancelCall,
    ChooseCall
}
public enum AdminMenu
{
    Exit,
    GetClock,
    PromotoClock,
    GetRiskRange,
    SetRiskRange,
    Reset,
    Initialize
}



//Module Assignment.cs
namespace DO;
/// <summary>
/// Assignment Entity represents an assignment of a volunteer to a call
/// </summary>
/// <param name="Id">The unique id of the assignment</param> 
/// <param name="callId">The id of the call</param> 
/// <param name="volunteerId">The id of the volunteer</param> 
/// <param name="start">The time the assignment started</param> 
/// <param name="end">The time the assignment ended</param>  
/// <param name="AssignmentEnd">The way the assignment ended</param> 
public record Assignment
(
    int Id,
    int CallId,
    int VolunteerId,
    DateTime Start,
    DateTime? End = null,
    AssignmentEnd? AssignmentEnd = null
)
{
    /// <summary>
    /// Default constructor
    /// </summary>
    public Assignment() : this(0, 0, 0, DateTime.Now) { }
}

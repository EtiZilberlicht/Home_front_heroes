//Module Call.cs
namespace DO;
/// <summary>
/// Call Entity represents a call for help
/// </summary>
/// <param name="Id">Uniqe id for a call created automatically</param> 
/// <param name="CallType">The type of help needed</param> 
/// <param name="Address">The address of the call</param>
/// <param name="Latitude">The latitude of the address</param> 
/// <param name="Longitude">The longitude of the address</param> 
/// <param name="Open">The time the call was opened by the manager</param> 
/// <param name="Description">The description of the call</param> 
/// <param name="MaxEnd">The time by which the call should be closed</param> 
public record Call
(
    int Id,
    CallType CallType,
    string Address,
    double Latitude,
    double Longitude,
    DateTime Open,
    string? Description = null,
    DateTime? MaxEnd = null
)
{
    /// <summary>
    /// Default constructor
    /// </summary>
    public Call() : this(0, CallType.Babysitting, "", 0, 0, DateTime.Now) { }
}

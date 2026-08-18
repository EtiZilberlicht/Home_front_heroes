//Module Volunteer.cs
namespace DO;
/// <summary>
/// Volunteer Entity represents a volunteer and his details
/// </summary>
/// <param name="Id">Uniqe id for a volunteer as in national id card</param> 
/// <param name="Name">The name of the volunteer</param> 
/// <param name="Phone">The phone number of the volunteer</param> 
/// <param name="Email">The email of the volunteer</param> 
/// <param name="Role">The role of the volunteer - Volunteer or Manager</param> 
/// <param name="IsActive">Is the volunteer active</param> 
/// <param name="DistanceType">The type of distance between the volunteer and the call</param> 
/// <param name="Password">The password of the volunteer for login</param> 
/// <param name="Address">The address of the volunteer</param> 
/// <param name="Latitude">The latitude of the address</param> 
/// <param name="Longitude">The longitude of the address</param> 
/// <param name="MaxDistance">The maximum distance between the volunteer and the call</param> 
public record Volunteer
(
    int Id,
    string Name,
    string Phone,
    string Email,
    Role Role,
    bool IsActive,
    DistanceType DistanceType,
    string? Password = null,
    string? Address = null,
    double? Latitude = null,
    double? Longitude = null,
    double? MaxDistance = null  
)
{
    /// <summary>
    /// Default constructor
    /// </summary>
    public Volunteer(): this(0, "", "", "", Role.Volunteer, false, DistanceType.Air) { }
}


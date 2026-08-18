namespace BlApi;

/// <summary>
/// a interface for the Bl
/// </summary>
public interface IBl
{
    IVolunteer Volunteer { get; }
    ICall Call { get; }
    IAdmin Admin { get; }
}

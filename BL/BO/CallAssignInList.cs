using Helpers;
namespace BO;

public class CallAssignInList
{
    public int? VolunteerId { get; set; }
    public string? VolunteerName { get; set; }
    public DateTime Start { get; init; }
    public DateTime? End { get; set; }
    public AssignmentEnd? EndType { get; set; }
    public override string ToString() => this.ToStringProperty();

}

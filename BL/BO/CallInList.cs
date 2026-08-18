using Helpers;
namespace BO;
public class CallInList
{
    public int? AssignmentId { get; set; }
    public int CallId { get; init; }
    public CallType CallType { get; init; }
    public DateTime Open { get; init; }
    public TimeSpan? TimeLeft { get; set; }
    public string? LastVolunteer { get; set; }
    public TimeSpan? TotalTime { get; set; }
    public CallStatus CallStatus { get; init; }
    public int TotalAssignments { get; init; }
    public override string ToString() => this.ToStringProperty();
}

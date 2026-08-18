using Helpers;

namespace BO;

public class ClosedCallInList
{
    public int Id { get; init; }
    public CallType CallType { get; init; }
    public required string FullAddress { get; init; }
    public DateTime OpenTime { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public AssignmentEnd AssignmentEnd { get; init; }
    public override string ToString() => this.ToStringProperty();


}

using Helpers;

namespace BO;

public class VolunteerInList
{
    public int Id { get; init; }
    public required string FullName { get; init; }
    public bool IsActive { get; init; }
    public int HandledCalls { get; init; }
    public int CancelledCalls { get; init; }
    public int ExpiredCallsByVol { get; init; }
    public int? CurrentCallId { get; set; }
    public CallType CallType { get; init; }
    public override string ToString() => this.ToStringProperty();
}

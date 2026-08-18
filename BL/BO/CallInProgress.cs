namespace BO;
using Helpers;
public class CallInProgress
{
    public int Id { get; init; }//assignment id
    public int CallId { get; init; }
    public CallType CallType { get; init; }
    public string? Description { get; set; }
    public required string FullAddress { get; init; }
    public DateTime OpenTime { get; init; }
    public DateTime? MaxEndTime { get; set; }
    public DateTime StartTime { get; init; }
    public double DistanceFromVol { get; init; }//distance of call from volunteer
    public  CallStatus CallStatus { get; init; }
    public override string ToString() => this.ToStringProperty();
}

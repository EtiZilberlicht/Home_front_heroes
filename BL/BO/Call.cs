using Helpers;
namespace BO;
public class Call
{
    public int CallId { get; init; }
    public CallType CallType { get; init; }
    public string? Description { get; set; }
    public required string Address { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime Open { get; init; }
    public DateTime? MaxEnd { get; set; }
    public CallStatus CallStatus { get; init; }
    public List<BO.CallAssignInList>? CallAssignLst { get; set; } = null;
    public override string ToString() => this.ToStringProperty();
}

using Helpers;
namespace BO;
public class OpenCallInList
{
    public int CallId { get; init; }
    public CallType CallType { get; init; }
    public string? Description { get; set; }
    public required string Address { get; init; }
    public DateTime OpenTime { get; init; }
    public DateTime? MaxEnd { get; set; }
    public double Distance { get; init; }
    public override string ToString() => this.ToStringProperty();

}

using Helpers;
namespace BO;

public class Volunteer
{
    public int Id { get; init; }
    public required string FullName { get; init; }
    public required string PhoneNumber { get; init; }
    public required string Email { get; init; }
    public string? Password { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public BO.Role Role { get; init; }
    public bool IsActive { get; init; }
    public double? MaxDistance { get; set; }
    public DistanceType DistanceType { get; init; }
    public int HandledCalls { get; init; }
    public int CancelledCalls { get; init; }
    public int ExpiredCallsByVol { get; init; }
    public BO.CallInProgress? CallInProgress { get; init; }
    public override string ToString() => this.ToStringProperty();

}

namespace WebApp12334.Models;

// OVapi Models
public class OvApiStop
{
    public Dictionary<string, OvApiPass>? Passes { get; set; } = new();
}
public class OvApiPass
{
    public string? LinePublicNumber { get; set; }
    public string? DestinationName50 { get; set; }
    public string? TargetArrivalTime { get; set; }
    public string? ExpectedArrivalTime { get; set; }
    public string? TargetDepartureTime { get; set; }
    public string? ExpectedDepartureTime { get; set; }
    public string? SideCode { get; set; } = "";
}

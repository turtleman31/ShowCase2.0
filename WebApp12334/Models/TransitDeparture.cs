namespace WebApp12334.Models;

public class TransitDeparture
{
    public string Time { get; set; } = "";
    public string ActualTime { get; set; } = "";
    public string ArrivalTime { get; set; } = "";
    public string ActualArrivalTime { get; set; } = "";
    public string DelayAmount { get; set; } = "";
    public int DelayMinutes { get; set; }
    public string Line { get; set; } = "";
    public string Type { get; set; } = "";
    public string Destination { get; set; } = "";
    public string Platform { get; set; } = "-";
    public string ActualPlatform { get; set; } = "";
    public string ArrivalPlatform { get; set; } = "-";
    public string ActualArrivalPlatform { get; set; } = "";
    public string Status { get; set; } = "";
    public bool IsDelayed { get; set; }
    public bool HasDisruption { get; set; }
    public string DisruptionMessage { get; set; } = "";
    public List<string> Via { get; set; } = new();
    public string TrainModel { get; set; } = "";
    public int NumberOfParts { get; set; }
    public bool HasDetailedStock { get; set; } // Added to track if details are loaded
    public string TrainNumber { get; set; } = ""; // Added for Journey Detail lookup
}

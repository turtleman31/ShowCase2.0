namespace WebApp12334.Models;

// NS API Models
public class NsApiResponse
{
    public NsPayload? payload { get; set; }
}
public class NsPayload
{
    public List<NsDeparture>? departures { get; set; }
}
public class NsDeparture
{
    public string? direction { get; set; }
    public string? trainCategory { get; set; }
    public string? plannedDateTime { get; set; }
    public string? actualDateTime { get; set; }
    public string? plannedTrack { get; set; }
    public string? actualTrack { get; set; }
    public List<NsRouteStation>? routeStations { get; set; }
    public NsProduct? product { get; set; } // Added to get train number
}
public class NsRouteStation
{
    public string? mediumName { get; set; }
}

public class NsTripResponse
{
    public List<NsTrip>? trips { get; set; }
}
public class NsTrip
{
    public string? status { get; set; }
    public List<NsLeg>? legs { get; set; }
}
public class NsLeg
{
    public NsLocation? origin { get; set; }
    public NsLocation? destination { get; set; }
    public NsProduct? product { get; set; }
    public List<NsStop>? stops { get; set; }
}
public class NsLocation
{
    public string? name { get; set; }
    public string? plannedDateTime { get; set; }
    public string? actualDateTime { get; set; }
    public string? plannedTrack { get; set; }
    public string? actualTrack { get; set; }
}
public class NsProduct
{
    public string? categoryCode { get; set; }
    public string? longCategoryName { get; set; }
    public string? number { get; set; } // Added
}
public class NsStop
{
    public string? name { get; set; }
}

public class NsJourneyDetailResponse
{
    public NsJourneyPayload? payload { get; set; }
}

public class NsJourneyPayload
{
    public List<NsJourneyStop>? stops { get; set; }
}

public class NsJourneyStop
{
    public string? id { get; set; }
    public NsJourneyStopInfo? stop { get; set; }
    public NsStock? plannedStock { get; set; }
    public NsStock? actualStock { get; set; }
}

public class NsJourneyStopInfo
{
    public string? name { get; set; }
    public string? uicCode { get; set; }
}

public class NsStock
{
    public string? trainType { get; set; }
    public int numberOfParts { get; set; }
    public List<NsTrainPart>? trainParts { get; set; }
}

public class NsTrainPart
{
    public string? stockIdentifier { get; set; }
    public NsImage? image { get; set; }
}

public class NsImage
{
    public string? uri { get; set; }
}

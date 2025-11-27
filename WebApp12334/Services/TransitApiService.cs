using System.Net.Http.Json;

namespace WebApp12334.Services;

public class TransitApiService
{
    private readonly HttpClient _http;

    // User provided key
    private const string NsApiKey = "da812c4e4bb9476e919302afa481539d";

    public TransitApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<TransitDeparture>> GetTrainDepartures(string stationCode, DateTime? dateTime = null)
    {
        try
        {
            if (NsApiKey == "YOUR_NS_API_KEY_HERE")
            {
                Console.WriteLine("NS API Key not set. Returning mock data.");
                return GetMockTrainData(dateTime);
            }

            var url = $"https://gateway.apiportal.ns.nl/reisinformatie-api/api/v2/departures?station={stationCode}";
            if (dateTime.HasValue)
            {
                url += $"&dateTime={dateTime.Value:yyyy-MM-ddTHH:mm:ss}";
            }
            var request = new HttpRequestMessage(HttpMethod.Get, url);

            request.Headers.Add("Ocp-Apim-Subscription-Key", NsApiKey);

            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"NS API Error: {response.StatusCode}");
                return GetMockTrainData(dateTime);
            }

            var data = await response.Content.ReadFromJsonAsync<NsApiResponse>();
            return MapNsData(data);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching train data: {ex.Message}");
            return GetMockTrainData(dateTime);
        }
    }

    public async Task<List<TransitDeparture>> GetBusDepartures(string stopCode, DateTime? dateTime = null)
    {
        try
        {
            if (string.IsNullOrEmpty(stopCode) || stopCode == "STOP_CODE_HERE" || stopCode == "AMERSFOORT_STOP_CODE")
            {
                Console.WriteLine("Bus Stop Code not set. Returning mock data.");
                return GetMockBusData(dateTime);
            }

            // OVapi endpoint for a specific TimingPointCode (TPC)
            var response = await _http.GetFromJsonAsync<Dictionary<string, OvApiStop>>($"https://v0.ovapi.nl/tpc/{stopCode}");

            if (response != null && response.ContainsKey(stopCode))
            {
                return MapOvApiData(response[stopCode]);
            }

            return GetMockBusData(dateTime);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching bus data: {ex.Message}");
            Console.WriteLine($"Error fetching bus data: {ex.Message}");
            return GetMockBusData(dateTime);
        }
    }

    private List<TransitDeparture> MapNsData(NsApiResponse? data)
    {
        var list = new List<TransitDeparture>();
        if (data?.payload?.departures == null) return list;

        foreach (var dep in data.payload.departures)
        {
            var viaList = dep.routeStations?.Select(r => r.mediumName).ToList() ?? new List<string>();

            list.Add(new TransitDeparture
            {
                Time = DateTime.Parse(dep.plannedDateTime).ToString("HH:mm"),
                ActualTime = DateTime.Parse(dep.actualDateTime).ToString("HH:mm"),
                DelayAmount = (DateTime.Parse(dep.actualDateTime) - DateTime.Parse(dep.plannedDateTime)).TotalMinutes > 0
                    ? $"+{Math.Ceiling((DateTime.Parse(dep.actualDateTime) - DateTime.Parse(dep.plannedDateTime)).TotalMinutes)} min"
                    : "",
                Line = dep.trainCategory,
                Type = dep.trainCategory,
                Destination = dep.direction,
                Platform = dep.plannedTrack,
                Status = dep.actualDateTime != dep.plannedDateTime ? "Delayed" : "On Time",
                IsDelayed = dep.actualDateTime != dep.plannedDateTime,
                Via = viaList
            });
        }
        return list;
    }

    private List<TransitDeparture> MapOvApiData(OvApiStop stopData)
    {
        var list = new List<TransitDeparture>();
        if (stopData?.Passes == null) return list;

        foreach (var pass in stopData.Passes.Values)
        {
            list.Add(new TransitDeparture
            {
                Time = DateTime.Parse(pass.TargetArrivalTime).ToString("HH:mm"),
                ActualTime = DateTime.Parse(pass.ExpectedArrivalTime).ToString("HH:mm"),
                DelayAmount = (DateTime.Parse(pass.ExpectedArrivalTime) - DateTime.Parse(pass.TargetArrivalTime)).TotalMinutes > 0
                    ? $"+{Math.Ceiling((DateTime.Parse(pass.ExpectedArrivalTime) - DateTime.Parse(pass.TargetArrivalTime)).TotalMinutes)} min"
                    : "",
                Line = pass.LinePublicNumber,
                Type = "Bus",
                Destination = pass.DestinationName50,
                Platform = pass.SideCode ?? "-",
                Status = pass.TargetArrivalTime != pass.ExpectedArrivalTime ? "Delayed" : "On Time",
                IsDelayed = pass.TargetArrivalTime != pass.ExpectedArrivalTime
            });
        }

        // Sort by time
        return list.OrderBy(x => x.Time).ToList();
    }

    // Mock Data Fallbacks
    private List<TransitDeparture> GetMockTrainData(DateTime? startDateTime = null)
    {
        var list = new List<TransitDeparture>();
        var time = startDateTime ?? DateTime.Now;
        for (int i = 0; i < 5; i++)
        {
            list.Add(new TransitDeparture
            {
                Time = time.ToString("HH:mm"),
                ActualTime = time.ToString("HH:mm"),
                DelayAmount = "",
                Line = "IC",
                Type = "Intercity",
                Destination = "Zwolle",
                Platform = "5a",
                Status = "On Time"
            });
            time = time.AddMinutes(15);
        }
        return list;
    }

    private List<TransitDeparture> GetMockBusData(DateTime? startDateTime = null)
    {
        var list = new List<TransitDeparture>();
        var time = startDateTime ?? DateTime.Now;
        for (int i = 0; i < 5; i++)
        {
            list.Add(new TransitDeparture
            {
                Time = time.ToString("HH:mm"),
                ActualTime = time.ToString("HH:mm"),
                DelayAmount = "",
                Line = "76",
                Type = "Bus",
                Destination = "Amersfoort Centraal",
                Status = "On Time"
            });
            time = time.AddMinutes(30);
        }
        return list;
    }
}

// Data Models
public class TransitDeparture
{
    public string Time { get; set; } = "";
    public string ActualTime { get; set; } = "";
    public string DelayAmount { get; set; } = "";
    public string Line { get; set; } = "";
    public string Type { get; set; } = "";
    public string Destination { get; set; } = "";
    public string Platform { get; set; } = "-";
    public string Status { get; set; } = "";
    public bool IsDelayed { get; set; }
    public List<string> Via { get; set; } = new();
}

// NS API Models
public class NsApiResponse
{
    public NsPayload payload { get; set; }
}
public class NsPayload
{
    public List<NsDeparture> departures { get; set; }
}
public class NsDeparture
{
    public string direction { get; set; }
    public string trainCategory { get; set; }
    public string plannedDateTime { get; set; }
    public string actualDateTime { get; set; }
    public string plannedTrack { get; set; }
    public List<NsRouteStation> routeStations { get; set; }
}
public class NsRouteStation
{
    public string mediumName { get; set; }
}

// OVapi Models
public class OvApiStop
{
    public Dictionary<string, OvApiPass> Passes { get; set; } = new();
}
public class OvApiPass
{
    public string LinePublicNumber { get; set; }
    public string DestinationName50 { get; set; }
    public string TargetArrivalTime { get; set; }
    public string ExpectedArrivalTime { get; set; }
    public string SideCode { get; set; } = "";
}

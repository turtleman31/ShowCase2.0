using System.Net.Http.Json;
using WebApp12334.Models;

namespace WebApp12334.Services;

public class NsApiService
{
    private readonly HttpClient _http;

    // User provided key
    private const string NsApiKey = "da812c4e4bb9476e919302afa481539d";

    public NsApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<TransitDeparture>> GetTrainDepartures(string stationCode, DateTime? dateTime = null)
    {
        string url = "";
        try
        {
            if (NsApiKey == "YOUR_NS_API_KEY_HERE")
            {
                throw new Exception("NS API Key not set.");
            }

            // Use subscription-key query param to avoid header issues with proxies
            var nsUrl = $"https://gateway.apiportal.ns.nl/reisinformatie-api/api/v2/departures?station={stationCode}&subscription-key={NsApiKey}";
            if (dateTime.HasValue)
            {
                nsUrl += $"&dateTime={dateTime.Value:yyyy-MM-ddTHH:mm:ss}";
            }

            url = $"https://corsproxy.io/?{Uri.EscapeDataString(nsUrl)}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            // Header removed as we use query param now

            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[API ERROR] Status: {response.StatusCode}, URL: {url}, Content: {errorContent}");
                throw new HttpRequestException($"NS API Error: {response.StatusCode}. URL: {url}. Details: {errorContent}");
            }

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[API SUCCESS] URL: {url}, Length: {json.Length}");
             Console.WriteLine($"[API DATA] {json}"); // Uncomment for full dump if needed

            var data = System.Text.Json.JsonSerializer.Deserialize<NsApiResponse>(json);
            return MapNsData(data);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching train data: {ex.Message}");

            // If it's a network/JS fetch failure, attempt to fall back to local sample JSON
            if (ex is HttpRequestException || (ex.Message != null && ex.Message.Contains("Failed to fetch")))
            {
                try
                {
                    var localPath = "/sample-data/ns-departures.json";
                    Console.WriteLine($"Falling back to local sample data: {localPath}");
                    var localData = await _http.GetFromJsonAsync<NsApiResponse>(localPath);
                    return MapNsData(localData);
                }
                catch (Exception localEx)
                {
                    Console.WriteLine($"Local fallback failed for train data: {localEx.Message}");
                    return new List<TransitDeparture>();
                }
            }

            // For other unexpected errors (e.g., config), preserve throwing so caller can surface it
            throw new Exception($"Failed to fetch train data from {url}. Error: {ex.Message}", ex);
        }
    }

    public async Task<List<TransitDeparture>> GetTripAdvice(string fromStation, string toStation, DateTime? dateTime = null)
    {
        string url = "";
        try
        {
            if (NsApiKey == "YOUR_NS_API_KEY_HERE")
            {
                throw new Exception("NS API Key not set.");
            }

            // Use subscription-key query param to avoid header issues with proxies
            var nsUrl = $"https://gateway.apiportal.ns.nl/reisinformatie-api/api/v3/trips?fromStation={fromStation}&toStation={toStation}&subscription-key={NsApiKey}";
            if (dateTime.HasValue)
            {
                nsUrl += $"&dateTime={dateTime.Value:yyyy-MM-ddTHH:mm:ss}";
            }

            url = $"https://corsproxy.io/?{Uri.EscapeDataString(nsUrl)}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            // Header removed as we use query param now

            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[API ERROR] Status: {response.StatusCode}, URL: {url}, Content: {errorContent}");
                throw new HttpRequestException($"NS API Error: {response.StatusCode}. URL: {url}. Details: {errorContent}");
            }

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[API SUCCESS] URL: {url}, Length: {json.Length}");

            var data = System.Text.Json.JsonSerializer.Deserialize<NsTripResponse>(json);
            return MapNsTripData(data);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching trip data: {ex.Message}");

            // On network/JS fetch failures, try local fallback
            if (ex is HttpRequestException || (ex.Message != null && ex.Message.Contains("Failed to fetch")))
            {
                try
                {
                    var localPath = "/sample-data/ns-trips.json";
                    Console.WriteLine($"Falling back to local sample trip data: {localPath}");
                    var localData = await _http.GetFromJsonAsync<NsTripResponse>(localPath);
                    return MapNsTripData(localData);
                }
                catch (Exception localEx)
                {
                    Console.WriteLine($"Local fallback failed for trip data: {localEx.Message}");
                    return new List<TransitDeparture>();
                }
            }

            throw new Exception($"Failed to fetch trip data from {url}. Error: {ex.Message}", ex);
        }
    }

    public async Task<List<TransitDeparture>> GetJourneyDetail(string trainNumber, string stationCode, DateTime dateTime)
    {
        string url = "";
        try
        {
            if (NsApiKey == "YOUR_NS_API_KEY_HERE")
            {
                throw new Exception("NS API Key not set.");
            }

            // Use subscription-key query param
            var nsUrl = $"https://gateway.apiportal.ns.nl/reisinformatie-api/api/v2/journey?train={trainNumber}&station={stationCode}&dateTime={dateTime:yyyy-MM-ddTHH:mm:ss}&subscription-key={NsApiKey}";

            url = $"https://corsproxy.io/?{Uri.EscapeDataString(nsUrl)}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);

            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[API ERROR] Status: {response.StatusCode}, URL: {url}, Content: {errorContent}");
                throw new HttpRequestException($"NS API Error: {response.StatusCode}. URL: {url}. Details: {errorContent}");
            }

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[API SUCCESS] URL: {url}, Length: {json.Length}");

            var data = System.Text.Json.JsonSerializer.Deserialize<NsJourneyDetailResponse>(json);
            return MapNsJourneyDetail(data, stationCode);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching journey detail: {ex.Message}");
            // Return empty list or handle gracefully
            return new List<TransitDeparture>();
        }
    }

    private List<TransitDeparture> MapNsJourneyDetail(NsJourneyDetailResponse? data, string stationCode)
    {
        // This method is a bit different as we are extracting specific details to enrich the existing view
        // For now, we will return a single "dummy" departure object that holds the stock info
        // The UI will use this to populate the detail view.

        var list = new List<TransitDeparture>();
        if (data?.payload?.stops == null) return list;

        // Find the stop that matches the station code
        // The 'id' usually looks like "UT_0" for Utrecht, "AMF_0" for Amersfoort
        // We can try to match the start of the ID or the UIC code if we had it.
        // Let's try matching the start of the ID with the station code.
        
        var stop = data.payload.stops.FirstOrDefault(s => 
            (s.id != null && s.id.StartsWith(stationCode, StringComparison.OrdinalIgnoreCase)) ||
            (s.stop?.name != null && s.stop.name.Contains(stationCode, StringComparison.OrdinalIgnoreCase)) // Fallback
        );

        // If not found, maybe just take the first one that has stock info?
        if (stop == null)
        {
            stop = data.payload.stops.FirstOrDefault(s => s.actualStock != null || s.plannedStock != null);
        }

        if (stop == null) return list;

        var stock = stop.actualStock ?? stop.plannedStock;

        // Calculate total units (amount of parts)
        // The API returns 'numberOfParts' which is the total carriage count.
        int totalUnits = stock?.numberOfParts ?? 0;

        // Extract model name
        string model = stock?.trainType ?? "Unknown";

        // We return a single object with just the info we need
        list.Add(new TransitDeparture
        {
            TrainModel = model,
            NumberOfParts = totalUnits,
            HasDetailedStock = true
        });

        return list;
    }

    private List<TransitDeparture> MapNsTripData(NsTripResponse? data)
    {
        var list = new List<TransitDeparture>();
        if (data?.trips == null) return list;

        foreach (var trip in data.trips)
        {
            var leg = trip.legs?.FirstOrDefault();
            if (leg == null) continue;

            var origin = leg.origin;
            var destination = leg.destination;

            if (origin == null || destination == null) continue;

            // Infer Rolling Stock
            var (model, parts) = InferRollingStock(leg.product?.categoryCode);

            var plannedTime = DateTime.Parse(origin.plannedDateTime ?? DateTime.Now.ToString());
            var actualTime = DateTime.Parse(origin.actualDateTime ?? plannedTime.ToString());
            var plannedArrTime = DateTime.Parse(destination.plannedDateTime ?? DateTime.Now.ToString());
            var actualArrTime = DateTime.Parse(destination.actualDateTime ?? plannedArrTime.ToString());

            var delayMinutes = (int)Math.Ceiling((actualTime - plannedTime).TotalMinutes);

            list.Add(new TransitDeparture
            {
                Time = plannedTime.ToString("HH:mm"),
                ActualTime = actualTime.ToString("HH:mm"),
                ArrivalTime = plannedArrTime.ToString("HH:mm"),
                ActualArrivalTime = actualArrTime.ToString("HH:mm"),
                DelayAmount = delayMinutes > 0 ? $"+{delayMinutes} min" : "",
                DelayMinutes = delayMinutes,
                Line = leg.product?.categoryCode ?? "",
                Type = leg.product?.longCategoryName ?? "",
                Destination = trip.legs?.LastOrDefault()?.destination?.name ?? "",
                Platform = origin.plannedTrack ?? "-",
                ActualPlatform = origin.actualTrack ?? "",
                ArrivalPlatform = destination.plannedTrack ?? "-",
                ActualArrivalPlatform = destination.actualTrack ?? "",
                Status = trip.status == "CANCELLED" ? "Cancelled" : (origin.actualDateTime != origin.plannedDateTime ? "Delayed" : "On Time"),
                IsDelayed = origin.actualDateTime != origin.plannedDateTime,
                HasDisruption = trip.status == "CANCELLED" || delayMinutes > 5, // Simple logic for now
                DisruptionMessage = trip.status == "CANCELLED" ? "Cancelled" : (delayMinutes > 5 ? "Major Delay" : ""),
                Via = trip.legs?.SelectMany(l => l.stops?.Select(s => s.name ?? "") ?? new List<string>()).ToList() ?? new List<string>(),
                TrainModel = model,
                NumberOfParts = parts,
                TrainNumber = leg.product?.number ?? ""
            });
        }
        return list;
    }

    private (string Model, int Parts) InferRollingStock(string? categoryCode)
    {
        // Simulation logic based on service type
        var rnd = new Random();
        if (string.IsNullOrEmpty(categoryCode)) return ("Unknown", 0);

        if (categoryCode.Contains("IC") || categoryCode.Contains("Intercity"))
        {
            // Intercity: Mostly VIRM or ICM
            return rnd.Next(0, 2) == 0 ? ("VIRM", rnd.Next(0, 2) == 0 ? 4 : 6) : ("ICM", rnd.Next(0, 2) == 0 ? 3 : 4);
        }
        else if (categoryCode.Contains("SPR") || categoryCode.Contains("Sprinter"))
        {
            // Sprinter: Mostly SLT or SNG
            return rnd.Next(0, 2) == 0 ? ("SLT", rnd.Next(0, 2) == 0 ? 4 : 6) : ("SNG", rnd.Next(0, 2) == 0 ? 3 : 4);
        }

        return ("Unknown", 0);
    }

    private List<TransitDeparture> MapNsData(NsApiResponse? data)
    {
        var list = new List<TransitDeparture>();
        if (data?.payload?.departures == null) return list;

        foreach (var dep in data.payload.departures)
        {
            var viaList = dep.routeStations?.Select(r => r.mediumName ?? "").ToList() ?? new List<string>();
            var (model, parts) = InferRollingStock(dep.trainCategory);

            var plannedTime = DateTime.Parse(dep.plannedDateTime ?? DateTime.Now.ToString());
            var actualTime = DateTime.Parse(dep.actualDateTime ?? plannedTime.ToString());
            var delayMinutes = (int)Math.Ceiling((actualTime - plannedTime).TotalMinutes);

            list.Add(new TransitDeparture
            {
                Time = plannedTime.ToString("HH:mm"),
                ActualTime = actualTime.ToString("HH:mm"),
                DelayAmount = delayMinutes > 0 ? $"+{delayMinutes} min" : "",
                DelayMinutes = delayMinutes,
                Line = dep.trainCategory ?? "",
                Type = dep.trainCategory ?? "",
                Destination = dep.direction ?? "",
                Platform = dep.plannedTrack ?? "-",
                ActualPlatform = dep.actualTrack ?? "",
                Status = dep.actualDateTime != dep.plannedDateTime ? "Delayed" : "On Time",
                IsDelayed = dep.actualDateTime != dep.plannedDateTime,
                HasDisruption = delayMinutes > 5,
                DisruptionMessage = delayMinutes > 5 ? "Major Delay" : "",
                Via = viaList,
                TrainModel = model,
                NumberOfParts = parts,
                TrainNumber = dep.product?.number ?? ""
            });
        }
        return list;
    }
}

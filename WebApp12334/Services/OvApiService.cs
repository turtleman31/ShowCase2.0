using System.Net.Http.Json;
using WebApp12334.Models;

namespace WebApp12334.Services;

public class OvApiService
{
    private readonly HttpClient _http;

    public OvApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<TransitDeparture>> GetBusDepartures(string stopCode, DateTime? dateTime = null)
    {
        string url = "";
        try
        {
            if (string.IsNullOrEmpty(stopCode) || stopCode == "STOP_CODE_HERE" || stopCode == "AMERSFOORT_STOP_CODE")
            {
                throw new Exception("Bus Stop Code not set.");
            }

            // OVapi endpoint for a specific TimingPointCode (TPC)
            url = $"https://api.codetabs.com/v1/proxy?quest={Uri.EscapeDataString($"https://v0.ovapi.nl/tpc/{stopCode}")}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var response = await _http.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"OVapi Error: {response.StatusCode}. URL: {url}. Details: {errorContent}");
            }

            var data = await response.Content.ReadFromJsonAsync<Dictionary<string, OvApiStop>>();

            if (data != null && data.ContainsKey(stopCode))
            {
                return MapOvApiData(data[stopCode]);
            }

            throw new Exception($"No data found for stop code {stopCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching bus data: {ex.Message}");

            // On network/JS fetch failures, attempt to load local sample data
            if (ex is HttpRequestException || (ex.Message != null && ex.Message.Contains("Failed to fetch")))
            {
                try
                {
                    var localPath = "/sample-data/ovapi-stop.json";
                    Console.WriteLine($"Falling back to local sample bus data: {localPath}");
                    var localDict = await _http.GetFromJsonAsync<Dictionary<string, OvApiStop>>(localPath);
                    if (localDict != null && localDict.ContainsKey(stopCode))
                    {
                        return MapOvApiData(localDict[stopCode]);
                    }

                    // If stopCode not present, attempt to return the first stop available
                    if (localDict != null && localDict.Count > 0)
                    {
                        return MapOvApiData(localDict.Values.First());
                    }

                    return new List<TransitDeparture>();
                }
                catch (Exception localEx)
                {
                    Console.WriteLine($"Local fallback failed for bus data: {localEx.Message}");
                    return new List<TransitDeparture>();
                }
            }

            throw new Exception($"Failed to fetch bus data from {url}. Error: {ex.Message}", ex);
        }
    }

    private List<TransitDeparture> MapOvApiData(OvApiStop stopData)
    {
        var list = new List<TransitDeparture>();
        if (stopData?.Passes == null) return list;

        foreach (var pass in stopData.Passes.Values)
        {
            // Use Departure times for the main display if available, otherwise fallback to Arrival
            var targetDepTimeStr = pass.TargetDepartureTime ?? pass.TargetArrivalTime ?? DateTime.Now.ToString();
            var expectedDepTimeStr = pass.ExpectedDepartureTime ?? pass.ExpectedArrivalTime ?? targetDepTimeStr;

            var targetTime = DateTime.Parse(targetDepTimeStr);
            var expectedTime = DateTime.Parse(expectedDepTimeStr);

            var delayMinutes = (int)Math.Ceiling((expectedTime - targetTime).TotalMinutes);

            // Estimate arrival at destination (e.g., +20 mins)
            var arrivalTime = targetTime.AddMinutes(20);
            var actualArrivalTime = expectedTime.AddMinutes(20);

            list.Add(new TransitDeparture
            {
                Time = targetTime.ToString("HH:mm"),
                ActualTime = expectedTime.ToString("HH:mm"),
                ArrivalTime = arrivalTime.ToString("HH:mm"),
                ActualArrivalTime = actualArrivalTime.ToString("HH:mm"),
                DelayAmount = delayMinutes > 0 ? $"+{delayMinutes} min" : "",
                DelayMinutes = delayMinutes,
                Line = pass.LinePublicNumber ?? "",
                Type = "Bus",
                Destination = pass.DestinationName50 ?? "",
                Platform = pass.SideCode ?? "-",
                Status = targetTime != expectedTime ? "Delayed" : "On Time",
                IsDelayed = targetTime != expectedTime,
                HasDisruption = delayMinutes > 10,
                DisruptionMessage = delayMinutes > 10 ? "Traffic Jam" : ""
            });
        }

        // Sort by time
        return list.OrderBy(x => x.Time).ToList();
    }
}

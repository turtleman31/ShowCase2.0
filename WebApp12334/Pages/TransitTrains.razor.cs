using Microsoft.AspNetCore.Components;
using WebApp12334.Models;
using WebApp12334.Services;

namespace WebApp12334.Pages;

public partial class TransitTrains
{
    [Inject]
    public NsApiService NsService { get; set; } = default!;

    private DateTime currentViewTime = DateTime.Now;
    private string currentRoute = "Zwolle"; // Default

    private List<TransitDeparture> outboundTrains = new();
    private List<TransitDeparture> returnTrains = new();

    private string? errorMessage;

    protected override async Task OnInitializedAsync()
    {
        await LoadTransitData();
    }

    private async Task ChangeTime(int minutes)
    {
        currentViewTime = currentViewTime.AddMinutes(minutes);
        await LoadTransitData();
    }

    private async Task ResetTime()
    {
        currentViewTime = DateTime.Now;
        await LoadTransitData();
    }

    private async Task ChangeRoute(string route)
    {
        currentRoute = route;
        await LoadTransitData();
    }

    private async Task LoadTransitData()
    {
        errorMessage = null; // Clear previous errors
        try
        {
            // --- Outbound: Amersfoort -> Destination ---
            var amersfoortTrains = await NsService.GetTripAdvice("Amersfoort Centraal", currentRoute, currentViewTime);
            outboundTrains = amersfoortTrains;

            // --- Return: Destination -> Amersfoort ---
            var rTrains = await NsService.GetTripAdvice(currentRoute, "Amersfoort Centraal", currentViewTime);
            returnTrains = rTrains;

            // Fire and forget enrichment
            _ = EnrichTrainData(outboundTrains, "Amf");
            _ = EnrichTrainData(returnTrains, GetStationCodeForRoute(currentRoute));
        }
        catch (Exception ex)
        {
            errorMessage = $"Failed to load train data: {ex.Message}";
            errorMessage += $"\n\nFull Details:\n{ex}";
            
            Console.WriteLine(ex);
            outboundTrains.Clear();
            returnTrains.Clear();
        }
    }

    private string GetStationCodeForRoute(string route)
    {
        return route switch
        {
            "Zwolle" => "Zl",
            "Almelo" => "Aml",
            "Utrecht" => "Ut",
            _ => "Amf"
        };
    }

    private async Task EnrichTrainData(List<TransitDeparture> trains, string stationCode)
    {
        // Limit to top 10 to avoid hammering the API
        var tasks = trains.Take(10).Select(async train =>
        {
            try
            {
                var details = await NsService.GetJourneyDetail(train.TrainNumber, stationCode, currentViewTime);
                var detail = details.FirstOrDefault();
                
                if (detail != null)
                {
                    train.TrainModel = detail.TrainModel;
                    train.NumberOfParts = detail.NumberOfParts;
                    train.HasDetailedStock = true;
                    await InvokeAsync(StateHasChanged);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enriching train {train.TrainNumber}: {ex.Message}");
            }
        });

        await Task.WhenAll(tasks);
    }

    private string GetTrainIconPath(string model)
    {
        if (string.IsNullOrEmpty(model)) return "";
        
        // Normalize model name
        var m = model.ToLower();
        if (m.Contains("virm")) return "/assets/train-icons/virm.svg";
        if (m.Contains("icng")) return "/assets/train-icons/icng.svg";
        if (m.Contains("slt")) return "/assets/train-icons/slt.svg";
        if (m.Contains("sng")) return "/assets/train-icons/sng.svg";
        if (m.Contains("ddz")) return "/assets/train-icons/ddz.svg";
        if (m.Contains("icm")) return "/assets/train-icons/icm.svg";
        
        return "/assets/train-icons/virm.svg"; // Default
    }
}

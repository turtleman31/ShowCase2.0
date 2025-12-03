using Microsoft.AspNetCore.Components;
using WebApp12334.Models;
using WebApp12334.Services;

namespace WebApp12334.Pages;

public partial class TransitBuses
{
    [Inject]
    public OvApiService OvService { get; set; } = default!;

    private DateTime currentViewTime = DateTime.Now;

    private List<TransitDeparture> outboundBuses = new();
    private List<TransitDeparture> returnBuses = new();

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

    private async Task LoadTransitData()
    {
        errorMessage = null; // Clear previous errors
        try
        {
            // --- Outbound: Bunschoten -> Amersfoort ---
            var bunschotenBuses = await OvService.GetBusDepartures("50720080", currentViewTime);
            outboundBuses = bunschotenBuses
                .Where(b => b.Destination.Contains("Amersfoort") || b.Line == "76" || b.Line == "276")
                .OrderBy(b => b.Time)
                .ToList();

            // --- Return: Amersfoort -> Bunschoten ---
            var amersfoortBuses = await OvService.GetBusDepartures("50425010", currentViewTime);
            returnBuses = amersfoortBuses
                .Where(b => b.Destination.Contains("Bunschoten") || b.Destination.Contains("Spakenburg") || b.Line == "76" || b.Line == "276")
                .OrderBy(b => b.Time)
                .ToList();
        }
        catch (Exception ex)
        {
            errorMessage = $"Failed to load bus data: {ex.Message}";
            errorMessage += $"\n\nFull Details:\n{ex}";
            
            Console.WriteLine(ex);
            outboundBuses.Clear();
            returnBuses.Clear();
        }
    }
}

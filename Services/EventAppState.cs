using System.Text.Json;
using Microsoft.JSInterop;

public class EventAppState
{
    private readonly IJSRuntime jSRuntime;

    public EventAppState(IJSRuntime jSRuntime) { this.jSRuntime = jSRuntime; }

    public async Task SaveEventAsync(List<EventModel> eventList)
    {
        var json = JsonSerializer.Serialize(eventList);
        await jSRuntime.InvokeVoidAsync("localStorage.setItem", "event", json);
    }

    public async Task<List<EventModel>> LoadEventsAsync()
    {
        var json = await jSRuntime.InvokeAsync<string>("localStorage.getItem", "event");

        if (string.IsNullOrEmpty(json)) { return new List<EventModel>(); }

        var eventList = JsonSerializer.Deserialize<List<EventModel>>(json);
        return eventList ?? new List<EventModel>();
    }
}
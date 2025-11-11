public class EventService
{
    private readonly List<EventModel> events = new();

    public List<EventModel> GetEvents()
    {
        return events;
    }
}
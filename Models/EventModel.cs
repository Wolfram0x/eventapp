using System.ComponentModel.DataAnnotations;

public class EventModel
{
    [Required(ErrorMessage = "Event Name is required.")]
    public string? EventName { get; set; }
    
    [Required(ErrorMessage = "Event Location is required.")]
    public string? EventLocation { get; set; }

    public string? EventDescription { get; set; }
    
    [Required(ErrorMessage = "Event Date is required.")]
    public DateTime EventDate { get; set; }

    public int ListNumber { get; set; }

    public string GetDescription()
    {
        if (String.IsNullOrEmpty(EventDescription)) { return "No description given."; }

        return EventDescription;
    }

    public List<RegistrationModel> EventAttendees { get; set; } = new();

    public List<RegistrationModel> GetAttendees()
    {
        return EventAttendees;
    }
}
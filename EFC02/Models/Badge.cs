namespace EventHubApp.Models;

public class Badge
{
    public int Id { get; set; }

    public string BadgeNumber { get; set; } = null!;
    public DateTime IssuedAt { get; set; }

    public string Tier { get; set; } = null!;

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = null!;
}

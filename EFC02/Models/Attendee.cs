namespace EventHubApp.Models;

public class Attendee
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;

    public Address Address { get; set; } = null!;

    public Badge? Badge { get; set; }

    public List<Registration> Registrations { get; set; } = new();
}

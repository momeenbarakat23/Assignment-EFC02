using System.ComponentModel.DataAnnotations;

namespace EventHubApp.Models;

public class OrganizerProfile
{
    [Key]
    public int OrganizerId { get; set; }

    public string? Bio { get; set; }
    public string? Website { get; set; }
    public string? LogoUrl { get; set; }

    public Organizer Organizer { get; set; } = null!;
}

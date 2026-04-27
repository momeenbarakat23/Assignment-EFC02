using EventHubApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHubApp.Configurations;

public class RegistrationConfig : IEntityTypeConfiguration<Registration>
{
    public void Configure(EntityTypeBuilder<Registration> builder)
    {
        builder.HasKey(r => new { r.AttendeeId, r.EventId });

        builder.Property(r => r.RegisteredAt)
               .HasDefaultValueSql("GETDATE()");
    }
}

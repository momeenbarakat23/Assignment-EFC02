using EventHubApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHubApp.Configurations;

public class AttendeeConfig : IEntityTypeConfiguration<Attendee>
{
    public void Configure(EntityTypeBuilder<Attendee> builder)
    {
        builder.HasKey(a => a.Id);

        builder.OwnsOne(a => a.Address);

        builder.HasOne(a => a.Badge)
               .WithOne(b => b.Attendee)
               .HasForeignKey<Badge>(b => b.AttendeeId);
    }
}

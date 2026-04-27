using EventHubApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHubApp.Configurations;

public class EventConfig : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title).IsRequired().HasMaxLength(200);

        builder.HasOne(e => e.ParentEvent)
               .WithMany(e => e.Sessions)
               .HasForeignKey(e => e.ParentEventId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.CreatedAt)
               .HasDefaultValueSql("GETDATE()");

        builder.Property(e => e.ModifiedAt)
               .HasDefaultValueSql("GETDATE()");
    }
}

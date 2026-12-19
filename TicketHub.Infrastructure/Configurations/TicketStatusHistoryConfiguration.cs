
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketHub.Domain.Entities;
using TicketHub.Infrastructure.Identity;

namespace TicketHub.Infrastructure.Configurations;

public class TicketStatusHistoryConfiguration
    : IEntityTypeConfiguration<TicketStatusHistory>
{
    public void Configure(EntityTypeBuilder<TicketStatusHistory> builder)
    {
        builder.HasKey(h => h.Id);

        builder.Property(h => h.OldStatus)
            .HasConversion<int>();

        builder.Property(h => h.NewStatus)
            .HasConversion<int>();

        builder.Property(h => h.ChangedByUserId)
            .IsRequired();

        builder.HasOne(h => h.Ticket)
            .WithMany(t => t.StatusHistory)
            .HasForeignKey(h => h.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(h => h.TicketId);

        builder.HasIndex(h => h.ChangedAt);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

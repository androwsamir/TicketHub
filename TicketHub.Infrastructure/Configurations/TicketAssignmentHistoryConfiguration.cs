
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketHub.Domain.Entities;
using TicketHub.Infrastructure.Identity;

namespace TicketHub.Infrastructure.Configurations;

public class TicketAssignmentHistoryConfiguration
    : IEntityTypeConfiguration<TicketAssignmentHistory>
{
    public void Configure(EntityTypeBuilder<TicketAssignmentHistory> builder)
    {
        builder.HasKey(h => h.Id);

        builder.Property(h => h.PreviousAssigneeId)
            .IsRequired(false);

        builder.Property(h => h.NewAssigneeId)
            .IsRequired(false);

        builder.Property(h => h.ChangedByUserId)
            .IsRequired();

        builder.Property(h => h.Reason)
            .HasMaxLength(500);

        builder.HasOne(h => h.Ticket)
            .WithMany(t => t.AssignmentHistory)
            .HasForeignKey(h => h.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(h => h.TicketId);

        builder.HasIndex(h => h.ChangedAt);

        // Previous Assignee
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(h => h.PreviousAssigneeId)
            .OnDelete(DeleteBehavior.Restrict);

        // New Assignee
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(h => h.NewAssigneeId)
            .OnDelete(DeleteBehavior.Restrict);

        // User who performed the change
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

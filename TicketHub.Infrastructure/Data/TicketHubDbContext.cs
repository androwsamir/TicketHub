
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TicketHub.Domain.Entities;
using TicketHub.Infrastructure.Identity;

namespace TicketHub.Infrastructure.Data;

public class TicketHubDbContext : IdentityDbContext<ApplicationUser>
{
    public TicketHubDbContext(
        DbContextOptions<TicketHubDbContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<TicketComment> TicketComments => Set<TicketComment>();

    public DbSet<TicketAssignmentHistory> TicketAssignmentHistories
        => Set<TicketAssignmentHistory>();

    public DbSet<TicketStatusHistory> TicketStatusHistories
        => Set<TicketStatusHistory>();


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(TicketHubDbContext).Assembly);
    }


}

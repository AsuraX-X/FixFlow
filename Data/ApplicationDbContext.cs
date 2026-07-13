using FixFlow.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FixFlow.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Ticket> Tickets { get; set; } = default!;
    public DbSet<TicketStatusHistory> TicketStatusHistories { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Seed roles
        var reporterRole = new IdentityRole
        {
            Id = "reporter-role-id",
            Name = "Reporter",
            NormalizedName = "REPORTER",
            ConcurrencyStamp = "6def701e-801d-4717-8443-3460b4c19e88"
        };

        var staffRole = new IdentityRole
        {
            Id = "staff-role-id",
            Name = "Staff",
            NormalizedName = "STAFF",
            ConcurrencyStamp = "c721ebd6-4a14-46a8-aadb-0cf5a811330e"
        };

        builder.Entity<IdentityRole>().HasData(reporterRole, staffRole);

        // Configure Ticket relationships
        builder.Entity<Ticket>()
            .HasOne<ApplicationUser>(t => t.Reporter)
            .WithMany()
            .HasForeignKey(t => t.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Ticket>()
            .HasOne<ApplicationUser>(t => t.AssignedTechnician)
            .WithMany()
            .HasForeignKey(t => t.AssignedTechnicianId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Ticket>()
            .HasMany(t => t.StatusHistory)
            .WithOne(h => h.Ticket)
            .HasForeignKey(h => h.TicketId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Stashly.Core.Entities;
using Stashly.Infrastructure.Identity;

namespace Stashly.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<RecurringRule> RecurringRules => Set<RecurringRule>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<RecurringItemPayment> RecurringItemPayments => Set<RecurringItemPayment>();
    public DbSet<SeededMonth> SeededMonths => Set<SeededMonth>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>(b =>
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.Name).IsRequired().HasMaxLength(100);
            b.Property(c => c.Color).IsRequired().HasMaxLength(16);
            b.HasIndex(c => c.UserId);

            b.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Transaction>(b =>
        {
            b.HasKey(t => t.Id);
            b.Property(t => t.Amount).HasPrecision(18, 2);
            b.Property(t => t.Note).IsRequired().HasMaxLength(500);
            b.HasIndex(t => new { t.UserId, t.Date });

            b.HasOne<Category>()
                .WithMany()
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            b.HasOne<RecurringRule>()
                .WithMany()
                .HasForeignKey(t => t.RecurringRuleId)
                .OnDelete(DeleteBehavior.SetNull);

            b.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<RecurringRule>(b =>
        {
            b.HasKey(r => r.Id);
            b.Property(r => r.Amount).HasPrecision(18, 2);
            b.Property(r => r.Note).HasMaxLength(500);
            b.Property(r => r.Start).IsRequired().HasMaxLength(7);
            b.HasIndex(r => r.UserId);

            b.HasOne<Category>()
                .WithMany()
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            b.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<RecurringItemPayment>(b =>
        {
            b.HasKey(x => new { x.RecurringRuleId, x.Month });
            b.Property(x => x.Month).HasMaxLength(7);

            b.HasOne<RecurringRule>()
                .WithMany()
                .HasForeignKey(x => x.RecurringRuleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Budget>(b =>
        {
            b.HasKey(x => x.CategoryId);
            b.Property(x => x.Amount).HasPrecision(18, 2);

            b.HasOne<Category>()
                .WithOne()
                .HasForeignKey<Budget>(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<SeededMonth>(b =>
        {
            b.HasKey(x => new { x.UserId, x.Month });
            b.Property(x => x.Month).HasMaxLength(7);

            b.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

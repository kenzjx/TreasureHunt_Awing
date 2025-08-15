using Microsoft.EntityFrameworkCore;

namespace Api.Model;

public class TreasureContext : DbContext
{
    public TreasureContext(DbContextOptions<TreasureContext> options) : base(options) {}

    public DbSet<Problem> Problems => Set<Problem>();
    public DbSet<Result> Results => Set<Result>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Problem>()
            .HasOne(p => p.Result)
            .WithOne(r => r.Problem)
            .HasForeignKey<Result>(r => r.ProblemId);
    }
}
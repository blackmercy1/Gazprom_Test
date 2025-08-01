using GazpromBackendTest.Domain.Entities;

namespace GazpromBackendTest.Infrastructure.Common.Persistence;

public sealed class GazpromDbContext : DbContext
{
    public DbSet<Offer> Offers { get; set; }
    public DbSet<Supplier>  Suppliers { get; set; }
    
    public GazpromDbContext(DbContextOptions<GazpromDbContext> options) : base(options)
    {
        if (Database.IsRelational()) // Не использовать на проде
            Database.Migrate();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}
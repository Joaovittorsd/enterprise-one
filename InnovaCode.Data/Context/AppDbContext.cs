using InnovaCode.Domain;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace InnovaCode.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Company> Companies { get; set; }
    public DbSet<CategoryGroup> CategoryGroups { get; set; }
    public DbSet<Category> Categories { get; set; }
}

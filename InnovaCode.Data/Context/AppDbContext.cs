using InnovaCode.Domain;
using Microsoft.EntityFrameworkCore;

namespace InnovaCode.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<Company> Companies { get; set; }
}

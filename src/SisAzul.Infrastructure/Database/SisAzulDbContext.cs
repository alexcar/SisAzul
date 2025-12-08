using Microsoft.EntityFrameworkCore;

namespace SisAzul.Infrastructure.Database;

public class SisAzulDbContext(DbContextOptions<SisAzulDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SisAzulDbContext).Assembly);
    }
}

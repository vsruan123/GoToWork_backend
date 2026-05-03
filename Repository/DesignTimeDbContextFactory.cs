using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Repository;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        var connectionString = "Host=127.0.0.1;Port=5432;Database=FactoryFinal;Username=postgres;Password=postgres;";

        optionsBuilder.UseNpgsql(connectionString, o => o.SetPostgresVersion(12, 2));

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
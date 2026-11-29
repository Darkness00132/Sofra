using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Sofra.Infrastructure.Persistent;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SofraDbContext>
{
    public SofraDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SofraDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=Sofra;Trusted_Connection=True;TrustServerCertificate=True;");

        return new SofraDbContext(optionsBuilder.Options);
    }
}



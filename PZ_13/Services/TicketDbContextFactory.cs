using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PZ_13.Services;

public class TicketDbContextFactory : IDesignTimeDbContextFactory<TicketDbContext>
{
    public TicketDbContext CreateDbContext(string[] args)
    {
        return new TicketDbContext(CreateOptions());
    }

    public static DbContextOptions<TicketDbContext> CreateOptions()
    {
        var connection = Environment.GetEnvironmentVariable("PZ13_CONNECTION");
        if (string.IsNullOrWhiteSpace(connection))
        {
            connection = @"Server=(localdb)\MSSQLLocalDB;Database=PZ13_Tickets;Integrated Security=True;TrustServerCertificate=True";
        }

        return new DbContextOptionsBuilder<TicketDbContext>()
            .UseSqlServer(connection)
            .Options;
    }
}

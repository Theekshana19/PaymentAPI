using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace PaymentAPI.Models
{
    // Design-time factory to create PaymentDetailContext for EF tools (migrations)
    public class PaymentDetailContextFactory : IDesignTimeDbContextFactory<PaymentDetailContext>
    {
        public PaymentDetailContext CreateDbContext(string[] args)
        {
            // Build configuration to read the connection string from appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("DevConnection")
                ?? "Server=localhost\\SQLEXPRESS;Database=PaymentDetailDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

            var optionsBuilder = new DbContextOptionsBuilder<PaymentDetailContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new PaymentDetailContext(optionsBuilder.Options);
        }
    }
}

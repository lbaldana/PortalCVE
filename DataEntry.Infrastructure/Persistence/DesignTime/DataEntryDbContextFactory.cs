using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DataEntry.Infrastructure.Persistence.DesignTime
{
    public class DataEntryDbContextFactory : IDesignTimeDbContextFactory<DataEntryDbContext>
    {
        private readonly ICryptUtil _cryptUtil;


        public DataEntryDbContextFactory()
        {
            _cryptUtil = new CryptUtil();
        }
        public DataEntryDbContext CreateDbContext(string[] args)
        {
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../DataEntry.Presentation.API");

            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath);


            if (File.Exists("appsettings.Development.json"))
                builder.AddJsonFile("appsettings.Development.json", optional: true);
            else
                builder.AddJsonFile("appsettings.json", optional: false);


            var configuration = builder.Build();


            var optionsBuilder = new DbContextOptionsBuilder<DataEntryDbContext>();

            string connectionString = configuration.GetConnectionString("DefaultConnection");
            connectionString = _cryptUtil.Decrypt(connectionString);

            optionsBuilder
                   .UseSqlServer(
                       connectionString,
                       sql => sql.CommandTimeout(120) // 120s
                   );

            return new DataEntryDbContext(optionsBuilder.Options);
        }
    }

}
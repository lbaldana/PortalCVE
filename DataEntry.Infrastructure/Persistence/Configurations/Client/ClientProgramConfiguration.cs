using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração do Entity Framework para a entidade ClientProgram
    /// </summary>
    public class ClientProgramConfiguration : IEntityTypeConfiguration<ClientProgram>
    {
        public void Configure(EntityTypeBuilder<ClientProgram> builder)
        {
            builder.ToTable("ClientPrograms", "Client");

            builder.HasKey(cp => cp.Id);

            builder.Property(cp => cp.Id)
                .ValueGeneratedOnAdd();

            builder.Property(cp => cp.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(cp => cp.Description)
                .HasMaxLength(500);

            builder.Property(cp => cp.Code)
                .HasMaxLength(50);

            builder.Property(cp => cp.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(cp => cp.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(cp => cp.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // Índices
            builder.HasIndex(cp => cp.Name)
                .IsUnique();

            builder.HasIndex(cp => cp.Code)
                .IsUnique()
                .HasFilter("[Code] IS NOT NULL");

            builder.HasIndex(cp => cp.IsActive);

            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new ClientProgram { Id = 1, Name = "Deloitte Private", Code = "DELLOITTE_PRIVATE", IsActive = true , CreatedDate = seedDate, ModifiedDate = seedDate },
                new ClientProgram { Id = 2, Name = "Growth", Code = "GROWTH", IsActive = true , CreatedDate = seedDate, ModifiedDate = seedDate },
                new ClientProgram { Id = 3, Name = "Global Strategic", Code = "GLOBAL_STRATEGIC", IsActive = true , CreatedDate = seedDate, ModifiedDate = seedDate },
                new ClientProgram { Id = 4, Name = "Global Crow Jewels", Code = "GLOBAL_CROW_JEWELS", IsActive = true , CreatedDate = seedDate, ModifiedDate = seedDate },
                new ClientProgram { Id = 5, Name = "Target Regions", Code = "TARGET_REGIONS", IsActive = true , CreatedDate = seedDate, ModifiedDate = seedDate }
            );
        }
    }
} 
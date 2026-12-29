using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    /// <summary>
    /// Configuração do Entity Framework para a entidade PrivateClientCategory
    /// </summary>
    public class PrivateClientCategoryConfiguration : IEntityTypeConfiguration<PrivateClientCategory>
    {
        public void Configure(EntityTypeBuilder<PrivateClientCategory> builder)
        {
            builder.ToTable("PrivateClientCategories", "Client");

            builder.HasKey(pcc => pcc.Id);

            builder.Property(pcc => pcc.Id)
                .ValueGeneratedOnAdd();

            builder.Property(pcc => pcc.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(pcc => pcc.Description)
                .HasMaxLength(500);

            builder.Property(pcc => pcc.Code)
                .HasMaxLength(50);

            builder.Property(pcc => pcc.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(pcc => pcc.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(pcc => pcc.ModifiedDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // Índices
            builder.HasIndex(pcc => pcc.Name)
                .IsUnique();

            builder.HasIndex(pcc => pcc.Code)
                .IsUnique()
                .HasFilter("[Code] IS NOT NULL");

            builder.HasIndex(pcc => pcc.IsActive);

            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new PrivateClientCategory { Id = 1, Name = "Private Equity", Code = "PRV_EQ", IsActive = true , CreatedDate = seedDate, ModifiedDate = seedDate },
                new PrivateClientCategory { Id = 2, Name = "Scale Ups", Code = "SCL_UP", IsActive = true , CreatedDate = seedDate, ModifiedDate = seedDate },
                new PrivateClientCategory { Id = 3, Name = "Family Company", Code = "FAM_CO", IsActive = true , CreatedDate = seedDate, ModifiedDate = seedDate },
                new PrivateClientCategory { Id = 4, Name = "Private Company", Code = "PRV_CO", IsActive = true , CreatedDate = seedDate, ModifiedDate = seedDate }
            );
        }
    }
} 
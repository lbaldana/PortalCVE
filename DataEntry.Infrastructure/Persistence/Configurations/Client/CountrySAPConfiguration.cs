using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    public class CountrySAPConfiguration : IEntityTypeConfiguration<CountrySAP>
    {
        public void Configure(EntityTypeBuilder<CountrySAP> builder)
        {
            builder.ToTable("CountrySAP", "Client");

            builder.HasKey(c => c.CountryID);
            builder.Property(c => c.CountryID).ValueGeneratedOnAdd();

            builder.Property(c => c.CountryPrefix)
                   .IsRequired()
                   .HasMaxLength(2);

            builder.Property(c => c.ZipCodeLength)
                    .IsRequired();

            builder.Property(c => c.ZipCodeRule)
                    .IsRequired();

            builder.Property(c => c.ZipCodeRequired)
                   .HasDefaultValue(false);

            builder.Property(c => c.CountryName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(c => c.Region)
                   .HasMaxLength(50)
                   .IsRequired();
        }
    }
}

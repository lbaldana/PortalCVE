using DataEntry.Client.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Client
{
    public class CountryStatesSAPConfiguration : IEntityTypeConfiguration<CountryStatesSAP>
    {
        public void Configure(EntityTypeBuilder<CountryStatesSAP> builder)
        {
            builder.ToTable("CountryStatesSAP", "Client");

            builder.HasKey(cs => cs.Id);

            builder.Property(cs => cs.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(cs => cs.CountryPrefix)
                   .IsRequired()
                   .HasMaxLength(2);

            builder.Property(cs => cs.States)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(cs => cs.StatesName)
                   .IsRequired()
                   .HasMaxLength(100);

        }
    }
}

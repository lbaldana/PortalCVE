
using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SystemProfileConfiguration : IEntityTypeConfiguration<SystemProfile>
{
    public void Configure(EntityTypeBuilder<SystemProfile> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasData(
            new SystemProfile{   Id = 1,   Name = "Administrador"},
            new SystemProfile { Id = 2, Name = "Executivo" },
            new SystemProfile { Id = 3, Name = "Central de cadastro" }


       );
    }

}



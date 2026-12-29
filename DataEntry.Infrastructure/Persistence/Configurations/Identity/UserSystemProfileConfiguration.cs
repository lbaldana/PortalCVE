
using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

public class UserSystemProfileConfiguration : IEntityTypeConfiguration<UserSystemProfile>
{
    public void Configure(EntityTypeBuilder<UserSystemProfile> builder)
    {
        builder.HasKey(c => c.Id);
        builder.HasData(
        new UserSystemProfile { Id = 1, SystemProfileId = 1, UserId = 2 },
        new UserSystemProfile { Id = 2, SystemProfileId = 1, UserId = 3 },

        new UserSystemProfile { Id = 101, SystemProfileId = 2, UserId = 101 },
        new UserSystemProfile { Id = 102, SystemProfileId = 2, UserId = 102 },
        new UserSystemProfile { Id = 103, SystemProfileId = 2, UserId = 103 },
        new UserSystemProfile { Id = 104, SystemProfileId = 3, UserId = 104 },
        new UserSystemProfile { Id = 105, SystemProfileId = 3, UserId = 105 },
        new UserSystemProfile { Id = 106, SystemProfileId = 3, UserId = 106 },
        new UserSystemProfile { Id = 107, SystemProfileId = 3, UserId = 107 }
        );

        
    }
}



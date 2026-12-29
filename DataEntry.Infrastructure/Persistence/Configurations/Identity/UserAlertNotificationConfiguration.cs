
using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserAlertNotificationConfiguration : IEntityTypeConfiguration<UserAlertNotification>
{
    public void Configure(EntityTypeBuilder<UserAlertNotification> builder)
    {
        builder.HasKey(c => c.Id);


        builder.HasData(
            new UserAlertNotification
            {
                Id = 1,
                Type = "Alerta",
                Subject = "Bem-Vindo(a)",
                Body = "Bem-Vindo(a), ao portal data entry.",
                Description = "Bem-Vindo(a), ao portal data entry.",
                CreatedDate =  new DateTime(2025, 8, 15),
                ReadDate = null,
                UserSenderId = 1,
                UserRecipientId = null
            }
          );

    }
}



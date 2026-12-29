using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserPrivacyPolicyAcceptConfiguration : IEntityTypeConfiguration<UserPrivacyPolicyAccept>
{
    public void Configure(EntityTypeBuilder<UserPrivacyPolicyAccept> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict); // ou .NoAction se preferir

        builder.HasOne(c => c.PrivacyPolicy)
            .WithMany()
            .HasForeignKey(c => c.PrivacyPolicyId)
            .OnDelete(DeleteBehavior.Cascade); // ou .Restrict se quiser evitar cascata aqui também

        builder.Property(c => c.UserHost)
            .IsRequired();
    }
}

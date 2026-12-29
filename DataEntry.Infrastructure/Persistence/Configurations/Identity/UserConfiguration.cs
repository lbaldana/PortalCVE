using DataEntry.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataEntry.Infrastructure.Persistence.Configurations.Identity
{
    /// <summary>
    /// Configuração da entidade User - Usuários internos da Deloitte
    /// </summary>
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // ===== CONFIGURAÇÃO DA TABELA =====
            builder.ToTable("User", "Identity");

            // Chave primária
            builder.HasKey(p => p.UserID);

            // ===== CONFIGURAÇÃO DOS IDENTIFICADORES EXTERNOS =====
            builder.Property(p => p.UserSmartnetId)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(p => p.UserJupiterId)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(p => p.UserGuid)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(p => p.GlobalEmployeeCode)
                .HasMaxLength(50)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DAS INFORMAÇÕES PESSOAIS =====
            builder.Property(p => p.Email)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            // ===== CONFIGURAÇÃO DOS RELACIONAMENTOS =====
            builder.Property(p => p.AreaID)
                .IsRequired(false);

            builder.Property(p => p.Function)
                .HasMaxLength(100)
                .IsRequired(false);

            // ===== CONFIGURAÇÃO DO STATUS E AUDITORIA =====
            builder.Property(p => p.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(p => p.LastLoginAt)
                .IsRequired(false);

            builder.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // ===== RELACIONAMENTOS =====

            // Relacionamento com Area (N:1)
            builder.HasOne(p => p.Area)
                .WithMany(a => a.Users)
                .HasForeignKey(p => p.AreaID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // ===== INDEXES PARA PERFORMANCE =====

            // Indexes para identificadores externos
            builder.HasIndex(p => p.UserSmartnetId)
                .HasDatabaseName("IX_User_UserSmartnetId");

            builder.HasIndex(p => p.UserJupiterId)
                .HasDatabaseName("IX_User_UserJupiterId");

            builder.HasIndex(p => p.UserGuid)
                .HasDatabaseName("IX_User_UserGuid");

            builder.HasIndex(p => p.GlobalEmployeeCode)
                .HasDatabaseName("IX_User_GlobalEmployeeCode");

            // Indexes para informações pessoais
            builder.HasIndex(p => p.Email)
                .IsUnique()
                .HasDatabaseName("IX_User_Email_Unique");

            builder.HasIndex(p => p.Name)
                .HasDatabaseName("IX_User_Name");

            // Index para relacionamento com área
            builder.HasIndex(p => p.AreaID)
                .HasDatabaseName("IX_User_AreaID");

            // Index para função
            builder.HasIndex(p => p.Function)
                .HasDatabaseName("IX_User_Function");

            // Index para status
            builder.HasIndex(p => p.IsActive)
                .HasDatabaseName("IX_User_IsActive");

            // Indexes compostos para consultas específicas
            builder.HasIndex(p => new { p.AreaID, p.IsActive })
                .HasDatabaseName("IX_User_AreaID_IsActive");

            builder.HasIndex(p => new { p.Function, p.IsActive })
                .HasDatabaseName("IX_User_Function_IsActive");

            builder.HasIndex(p => new { p.Email, p.IsActive })
                .HasDatabaseName("IX_User_Email_IsActive");

            // Indexes para auditoria
            builder.HasIndex(p => p.CreatedAt)
                .HasDatabaseName("IX_User_CreatedAt");

            builder.HasIndex(p => p.LastLoginAt)
                .HasDatabaseName("IX_User_LastLoginAt");



            builder.HasData(
new User
{
    UserID = 1,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "cvedataentry@deloitte.com",
    Name = "Portal DataEntry",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 15),
    LastLoginAt = null,
    IsActive = true
},
new User
{
    UserID = 2,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "pnakakoge@deloitte.com",
    Name = "Paulo Nakakoge",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 15),
    LastLoginAt = null,
    IsActive = true
},
new User
{
    UserID = 3,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "andreipinto@deloitte.com",
    Name = "Andrei Gabriel",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 15),
    LastLoginAt = null,
    IsActive = true
},
new User
{
    UserID = 101,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "raissasilva@deloitte.com",
    Name = "Raissa",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 20),
    LastLoginAt = null,
    IsActive = true
},
new User
{
    UserID = 102,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "shigashi@deloitte.com",
    Name = "Suellen",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 20),
    LastLoginAt = null,
    IsActive = true
},
new User
{
    UserID = 103,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "luliana@deloitte.com",
    Name = "Ligia",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 20),
    LastLoginAt = null,
    IsActive = true
},
new User
{
    UserID = 104,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "lmeira@deloitte.com",
    Name = "Leticia",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 20),
    LastLoginAt = null,
    IsActive = true
},
new User
{
    UserID = 105,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "luizalbsilva@deloitte.com",
    Name = "Luiz",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 20),
    LastLoginAt = null,
    IsActive = true
},
new User
{
    UserID = 106,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "anishimura@deloitte.com",
    Name = "Agnes",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 20),
    LastLoginAt = null,
    IsActive = true
},
new User
{
    UserID = 107,
    UserSmartnetId = "",
    UserJupiterId = "",
    UserGuid = "",
    GlobalEmployeeCode = null,
    Email = "naoliveira@deloitte.com",
    Name = "Nay",
    AreaID = null,
    Function = "Teste",
    CreatedAt = new DateTime(2025, 8, 20),
    LastLoginAt = null,
    IsActive = true
});
        }
    }
}

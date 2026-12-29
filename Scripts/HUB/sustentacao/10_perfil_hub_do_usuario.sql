SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 10: o usuário tem o perfil HUB? (SOMENTE LEITURA)
   Uso: informar @Email e rodar tudo (F5).
   Perfil HUB = Central de Cadastro (3) ou Administrador (1). A API só aceita o perfil escolhido no login (cabeçalho do portal)
   se o usuário tiver esse perfil no cadastro (Identity.UserSystemProfile); senão, os campos do HUB ficam com o valor salvo.
   Resultados: 1. usuário; 2. perfis do usuário e se contam como HUB; 3. conclusão.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @Email NVARCHAR(255) = N'informe.o.email@empresa.com';   -- <<< e-mail do usuário

/* 1. Usuário */
SELECT u.UserID, u.Email, u.Name, u.IsActive FROM [Identity].[User] u WHERE u.Email = @Email;

/* 2. Perfis */
SELECT p.SystemProfileId, s.[Name] AS Perfil, CASE WHEN p.SystemProfileId IN (1, 3) THEN N'Sim' ELSE N'Não' END AS ContaComoHub
FROM [Identity].[User] u
JOIN [Identity].[UserSystemProfile] p ON p.UserId = u.UserID
LEFT JOIN [Identity].[SystemProfile] s ON s.Id = p.SystemProfileId
WHERE u.Email = @Email
ORDER BY p.SystemProfileId;

/* 3. Conclusão */
SELECT CASE
         WHEN NOT EXISTS (SELECT 1 FROM [Identity].[User] WHERE Email = @Email) THEN N'Usuário não está no cadastro: não acessa o portal'
         WHEN EXISTS (SELECT 1 FROM [Identity].[User] u JOIN [Identity].[UserSystemProfile] p ON p.UserId = u.UserID
                      WHERE u.Email = @Email AND p.SystemProfileId IN (1, 3))
           THEN N'Tem perfil HUB: precisa entrar no portal escolhendo Central de Cadastro ou Administrador'
         ELSE N'Sem perfil HUB: os campos do HUB ficam desabilitados e a API mantém o valor salvo'
       END AS Conclusao;

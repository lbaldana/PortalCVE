SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 02: por que um usuário não vê uma solicitação (SOMENTE LEITURA)
   Uso: informar @Email (o e-mail do login do usuário) e @Id e rodar tudo (F5).
   Regra (a mesma da API e da HUB.fn_GetOpportunitiesByUserAccess): o usuário vê a solicitação se ela não
   foi excluída e (é o criador) ou (é o Responsável Hub dela, desde 17/11) ou (é Team Member ativo dela) ou (o criador aparece,
   por e-mail, num projeto em que o usuário aparece por e-mail ou por nome) em Opportunity.OpportunitySecurityAccess.
   Leitura e escrita: criador, projeto em comum, Responsável Hub e Team Member Read/Write; só leitura: Team Member Read-Only sem outra regra.
   Desde 05/12 a Central de Cadastro e o Administrador (perfil escolhido no login e presente no cadastro) veem todas as não excluídas:
   o veredito abaixo é o da regra da solicitação; para eles, 14_visao_central_admin.sql.
   Resultados: 1. veredito e motivo; 2. projetos do usuário; 3. projetos do criador; 4. projetos em comum.
   Se o usuário vê a solicitação mas não abre a tela, o problema é de permissão: 03_acesso_do_usuario.sql.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @Email NVARCHAR(255) = N'informe.o.email@empresa.com';   -- <<< e-mail do usuário
DECLARE @Id    BIGINT        = 0;                                -- <<< Id da solicitação

DECLARE @Existe BIT = 0, @Excluida BIT = 0, @Criador NVARCHAR(255), @Status INT, @Responsavel NVARCHAR(255) = NULL;
SELECT @Existe = 1, @Excluida = ExclusaoLogica, @Criador = CriadoPorEmail, @Status = StatusSolicitacao
FROM HUB.HUBOpportunities WHERE Id = @Id;
-- Responsável Hub (AnalistaAtendimentoEmail): comparação positiva; coluna vazia não dá acesso
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoEmail') IS NOT NULL
    EXEC sp_executesql N'SELECT @r = AnalistaAtendimentoEmail FROM HUB.HUBOpportunities WHERE Id = @Id;', N'@r NVARCHAR(255) OUTPUT, @Id BIGINT', @Responsavel OUTPUT, @Id;

DECLARE @Membro NVARCHAR(40) = NULL;   -- acesso do usuário como Team Member ativo (Read/Write ou Read-Only)
IF OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NOT NULL
    EXEC sp_executesql N'SELECT TOP (1) @m = ISNULL(AcessoOportunidade, N''(acesso não informado)'') FROM HUB.HUBOpportunityTeamMember
        WHERE HUBOpportunityId = @Id AND Ativo = 1 AND UsuarioEmail = @Email;', N'@m NVARCHAR(40) OUTPUT, @Id BIGINT, @Email NVARCHAR(255)', @Membro OUTPUT, @Id, @Email;

DECLARE @TemAcesso BIT = CASE WHEN OBJECT_ID('Opportunity.OpportunitySecurityAccess', 'U') IS NULL THEN 0 ELSE 1 END;
DECLARE @ProjUsuario INT = 0, @ProjCriador INT = 0, @EmComum INT = 0;
IF @TemAcesso = 1
BEGIN
    SELECT @ProjUsuario = COUNT(DISTINCT ServiceProjectName) FROM Opportunity.OpportunitySecurityAccess
    WHERE (UserEmail = @Email OR UserName = @Email) AND ServiceProjectName IS NOT NULL;
    SELECT @ProjCriador = COUNT(DISTINCT ServiceProjectName) FROM Opportunity.OpportunitySecurityAccess
    WHERE UserEmail = @Criador AND ServiceProjectName IS NOT NULL;
    SELECT @EmComum = COUNT(DISTINCT u.ServiceProjectName)
    FROM Opportunity.OpportunitySecurityAccess u
    JOIN Opportunity.OpportunitySecurityAccess c ON c.ServiceProjectName = u.ServiceProjectName AND c.UserEmail = @Criador
    WHERE (u.UserEmail = @Email OR u.UserName = @Email);
END

/* 1. Veredito */
SELECT @Email AS Usuario, @Id AS Id, @Criador AS Criador,
       CASE WHEN @Existe = 0 THEN N'NÃO VÊ'
            WHEN @Excluida = 1 THEN N'NÃO VÊ'
            WHEN @Responsavel = @Email THEN N'VÊ'
            WHEN @Membro IS NOT NULL THEN N'VÊ'
            WHEN @Criador IS NULL THEN N'NÃO VÊ'
            WHEN @Criador = @Email THEN N'VÊ'
            WHEN @EmComum > 0 THEN N'VÊ'
            ELSE N'NÃO VÊ' END AS Veredito,
       CASE WHEN @Existe = 0 THEN N'Não existe solicitação com esse Id.'
            WHEN @Excluida = 1 THEN N'A solicitação foi excluída (exclusão lógica). Para desfazer: 06_restaurar_exclusao_logica.sql.'
            WHEN @Responsavel = @Email THEN N'O usuário é o Responsável Hub da solicitação: leitura e escrita, como um Team Member Read/Write (o que edita depende do perfil).'
            WHEN @Membro IS NOT NULL AND (@Criador = @Email OR @EmComum > 0) THEN N'O usuário é Team Member ativo (' + @Membro + N') e também criador ou de projeto em comum: leitura e escrita.'
            WHEN @Membro IS NOT NULL THEN N'O usuário é Team Member ativo (' + @Membro + N'): Read/Write edita; Read-Only só visualiza.'
            WHEN @Criador IS NULL THEN N'A solicitação não tem criador (CriadoPorEmail vazio).'
            WHEN @Criador = @Email THEN N'O usuário é o criador.'
            WHEN @EmComum > 0 THEN CONCAT(N'Usuário e criador têm ', @EmComum, ' projeto(s) em comum.')
            WHEN @TemAcesso = 0 THEN N'Não existe a tabela Opportunity.OpportunitySecurityAccess neste banco: só o criador vê.'
            WHEN @ProjUsuario = 0 THEN N'O usuário não aparece em nenhum projeto da tabela de acesso (nem por e-mail nem por nome).'
            WHEN @ProjCriador = 0 THEN N'O criador não aparece por e-mail em nenhum projeto da tabela de acesso.'
            ELSE N'Os dois têm projetos, mas nenhum em comum.' END AS Motivo,
       @Status AS StatusSolicitacao, @ProjUsuario AS ProjetosDoUsuario, @ProjCriador AS ProjetosDoCriador, @EmComum AS ProjetosEmComum;

IF @TemAcesso = 1
BEGIN
    /* 2. Projetos do usuário */
    SELECT DISTINCT N'usuário' AS De, ServiceProjectName AS Projeto,
           CASE WHEN UserEmail = @Email THEN 'por e-mail' ELSE 'por nome' END AS Como
    FROM Opportunity.OpportunitySecurityAccess
    WHERE (UserEmail = @Email OR UserName = @Email) AND ServiceProjectName IS NOT NULL
    ORDER BY Projeto;

    /* 3. Projetos do criador */
    SELECT DISTINCT 'criador' AS De, ServiceProjectName AS Projeto
    FROM Opportunity.OpportunitySecurityAccess
    WHERE UserEmail = @Criador AND ServiceProjectName IS NOT NULL
    ORDER BY Projeto;

    /* 4. Projetos em comum */
    SELECT DISTINCT u.ServiceProjectName AS ProjetoEmComum
    FROM Opportunity.OpportunitySecurityAccess u
    JOIN Opportunity.OpportunitySecurityAccess c ON c.ServiceProjectName = u.ServiceProjectName AND c.UserEmail = @Criador
    WHERE (u.UserEmail = @Email OR u.UserName = @Email)
    ORDER BY ProjetoEmComum;
END

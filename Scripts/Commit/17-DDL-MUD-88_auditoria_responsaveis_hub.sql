SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-88: quem e quando alterou Responsável Hub Riscos e Responsável Hub Finance (HUB.HUBOpportunities)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-88_auditoria_responsaveis_hub.sql
-- Colunas novas (NULL), gravadas pela API quando um usuário do HUB (Central de Cadastro ou Administrador) muda o responsável:
--   ResponsavelCelulaAlteradoPor  NVARCHAR(255) NULL - e-mail de quem alterou o Responsável Hub Riscos (coluna ResponsavelCelula)
--   ResponsavelCelulaAlteradoEm   DATETIME2     NULL - data e hora (UTC) da alteração
--   ResponsavelCSCAlteradoPor     NVARCHAR(255) NULL - e-mail de quem alterou o Responsável Hub Finance (coluna ResponsavelCSC)
--   ResponsavelCSCAlteradoEm      DATETIME2     NULL - data e hora (UTC) da alteração
-- Solicitações antigas ficam com as 4 colunas vazias. Idempotente: só cria o que não existe.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.HUBOpportunities não existe. Rode o Scripts/HUB/01 primeiro. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'ResponsavelCelulaAlteradoPor') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ResponsavelCelulaAlteradoPor] NVARCHAR(255) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ResponsavelCelulaAlteradoEm') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ResponsavelCelulaAlteradoEm] DATETIME2 NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ResponsavelCSCAlteradoPor') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ResponsavelCSCAlteradoPor] NVARCHAR(255) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ResponsavelCSCAlteradoEm') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ResponsavelCSCAlteradoEm] DATETIME2 NULL;

COMMIT TRANSACTION;
PRINT N'MUD-88: colunas de auditoria dos responsáveis do HUB conferidas.';
GO

-- Conferência: 4 linhas ok.
SELECT e.Coluna, TYPE_NAME(c.user_type_id) AS Tipo, c.max_length AS Tamanho, c.is_nullable AS AceitaNulo,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN c.is_nullable = 1 AND TYPE_NAME(c.user_type_id) = e.Tipo AND (e.Tipo <> N'nvarchar' OR c.max_length = 510) THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (1, N'ResponsavelCelulaAlteradoPor', N'nvarchar'), (2, N'ResponsavelCelulaAlteradoEm', N'datetime2'),
             (3, N'ResponsavelCSCAlteradoPor', N'nvarchar'), (4, N'ResponsavelCSCAlteradoEm', N'datetime2')) e (Ordem, Coluna, Tipo)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Coluna
ORDER BY e.Ordem;
GO

SET NOEXEC OFF;
GO

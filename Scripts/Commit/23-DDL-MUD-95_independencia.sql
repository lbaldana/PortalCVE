SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-95: aba Independência (campos e tipos de anexo)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-95_independencia.sql
-- Pré-requisitos: Scripts/HUB/01 e MUD-32 (coluna Aba em HUB.HUBOpportunityAnexoCategoria).
-- Colunas novas em HUB.HUBOpportunities, todas aceitam nulo (nenhuma é obrigatória para salvar nem para submeter):
--   CondicoesIndependencia, ClienteConstaDesc, NomeLcsp, LinkSrm.
-- Tipos de anexo da aba (Aba = INDEPENDENCIA): DESC - Pesquisa, SRM aprovado, DCCS - Resultado, DCCS - Ações.
-- Idempotente: só cria o que não existe. Não altera dados das solicitações. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
   OR OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria', N'U') IS NULL
   OR COL_LENGTH(N'HUB.HUBOpportunityAnexoCategoria', N'Aba') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities ou HUB.HUBOpportunityAnexoCategoria com a coluna Aba. Rode antes o Scripts/HUB/01 e a MUD-32. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'CondicoesIndependencia') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [CondicoesIndependencia] NVARCHAR(1500) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ClienteConstaDesc') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ClienteConstaDesc] BIT NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NomeLcsp') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [NomeLcsp] NVARCHAR(255) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'LinkSrm') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [LinkSrm] NVARCHAR(1000) NULL;

DECLARE @Tipos TABLE (Codigo NVARCHAR(50), Nome NVARCHAR(200), Ordem INT);
INSERT INTO @Tipos (Codigo, Nome, Ordem) VALUES
    (N'IND_DESC_PESQUISA',  N'DESC - Pesquisa',  110),
    (N'IND_SRM_APROVADO',   N'SRM aprovado',     120),
    (N'IND_DCCS_RESULTADO', N'DCCS - Resultado', 130),
    (N'IND_DCCS_ACOES',     N'DCCS - Ações',     140);

INSERT INTO [HUB].[HUBOpportunityAnexoCategoria] ([Codigo], [Nome], [Obrigatoria], [Ordem], [Ativa], [Teste], [Aba])
SELECT t.Codigo, t.Nome, 0, t.Ordem, 1, 0, N'INDEPENDENCIA'
FROM @Tipos t
WHERE NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexoCategoria] x WHERE x.Codigo = t.Codigo);
PRINT N'MUD-95: tipos de anexo incluídos: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 8 linhas ok (4 colunas e 4 tipos de anexo).
SELECT e.Item, e.Tipo AS Esperado,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN c.is_nullable = 1 AND TYPE_NAME(c.user_type_id) = e.Tipo AND (e.Tamanho IS NULL OR c.max_length = e.Tamanho) THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (N'CondicoesIndependencia', N'nvarchar', 3000), (N'ClienteConstaDesc', N'bit', NULL), (N'NomeLcsp', N'nvarchar', 510), (N'LinkSrm', N'nvarchar', 2000)) e (Item, Tipo, Tamanho)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Item
UNION ALL
SELECT e.Codigo, N'tipo de anexo',
       CASE WHEN c.Id IS NULL THEN N'FALTA' WHEN c.Ativa = 1 AND c.Aba = N'INDEPENDENCIA' THEN N'ok' ELSE N'DIVERGE' END
FROM (VALUES (N'IND_DESC_PESQUISA'), (N'IND_SRM_APROVADO'), (N'IND_DCCS_RESULTADO'), (N'IND_DCCS_ACOES')) e (Codigo)
LEFT JOIN [HUB].[HUBOpportunityAnexoCategoria] c ON c.Codigo = e.Codigo;
GO

SET NOEXEC OFF;
GO

SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-96: aba Riscos (Analista DRMS e tipos de anexo)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-96_riscos.sql
-- Pré-requisitos: Scripts/HUB/01, 04 e MUD-32.
-- Coluna nova em HUB.HUBOpportunities (aceita nulo): AnalistaDrms. Risco do cliente, do trabalho e final já existem desde o script 01.
-- Tipos de anexo da aba (Aba = RISCO): PMR, Proposta draft, PAF draft, Memorando e DRMS aprovado.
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

IF COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaDrms') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [AnalistaDrms] NVARCHAR(255) NULL;

DECLARE @Tipos TABLE (Codigo NVARCHAR(50), Nome NVARCHAR(200), Ordem INT);
INSERT INTO @Tipos (Codigo, Nome, Ordem) VALUES
    (N'RSC_PMR',            N'PMR (se aplicável)',                 210),
    (N'RSC_PROPOSTA_DRAFT', N'Proposta draft',                     220),
    (N'RSC_PAF_DRAFT',      N'PAF draft (aplicável apenas SR&T e T&T)', 230),
    (N'RSC_MEMORANDO',      N'Memorando (aplicável Auditoria)',    240),
    (N'RSC_DRMS_APROVADO',  N'DRMS aprovado',                      250);

INSERT INTO [HUB].[HUBOpportunityAnexoCategoria] ([Codigo], [Nome], [Obrigatoria], [Ordem], [Ativa], [Teste], [Aba])
SELECT t.Codigo, t.Nome, 0, t.Ordem, 1, 0, N'RISCO'
FROM @Tipos t
WHERE NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexoCategoria] x WHERE x.Codigo = t.Codigo);
PRINT N'MUD-96: tipos de anexo incluídos: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 11 linhas ok (coluna nova, 3 colunas já existentes, 5 tipos de anexo e 2 listas com 3 opções).
SELECT e.Item, e.Tipo AS Esperado,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN c.is_nullable = 1 AND TYPE_NAME(c.user_type_id) = e.Tipo THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (N'AnalistaDrms', N'nvarchar'), (N'RiscoCliente', N'nvarchar'), (N'RiscoTrabalho', N'nvarchar'), (N'Riscofinal', N'nvarchar')) e (Item, Tipo)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Item
UNION ALL
SELECT e.Codigo, N'tipo de anexo',
       CASE WHEN c.Id IS NULL THEN N'FALTA' WHEN c.Ativa = 1 AND c.Aba = N'RISCO' THEN N'ok' ELSE N'DIVERGE' END
FROM (VALUES (N'RSC_PMR'), (N'RSC_PROPOSTA_DRAFT'), (N'RSC_PAF_DRAFT'), (N'RSC_MEMORANDO'), (N'RSC_DRMS_APROVADO')) e (Codigo)
LEFT JOIN [HUB].[HUBOpportunityAnexoCategoria] c ON c.Codigo = e.Codigo
UNION ALL
SELECT e.Lista, N'lista com 3 opções',
       CASE WHEN (SELECT COUNT(*) FROM [HUB].[ERSOpcoesEscolha] o WHERE o.NomeInterno = e.Lista) >= 3 THEN N'ok' ELSE N'FALTA' END
FROM (VALUES (N'RiscoCliente'), (N'RiscoTrabalho')) e (Lista);
GO

SET NOEXEC OFF;
GO

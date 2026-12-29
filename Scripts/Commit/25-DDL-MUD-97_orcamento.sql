SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-97: aba Orçamento (campos e tipos de anexo)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-97_orcamento.sql
-- Pré-requisitos: Scripts/HUB/01 e MUD-32.
-- Colunas novas em HUB.HUBOpportunities, todas aceitam nulo (nenhuma é obrigatória para salvar nem para submeter):
--   NumeroEngagementCriado, ReembolsoDespesas, ReservadoTextoOrcamento. Número de envio da PAF já existe desde o script 01.
-- Tipos de anexo da aba (Aba = ORCAMENTO): Proposta Final e Aceite do cliente.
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

IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroEngagementCriado') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [NumeroEngagementCriado] NVARCHAR(100) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ReembolsoDespesas') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ReembolsoDespesas] NVARCHAR(100) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ReservadoTextoOrcamento') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ReservadoTextoOrcamento] NVARCHAR(MAX) NULL;

DECLARE @Tipos TABLE (Codigo NVARCHAR(50), Nome NVARCHAR(200), Ordem INT);
INSERT INTO @Tipos (Codigo, Nome, Ordem) VALUES
    (N'ORC_PROPOSTA_FINAL', N'Proposta Final',    310),
    (N'ORC_ACEITE_CLIENTE', N'Aceite do cliente', 320);

INSERT INTO [HUB].[HUBOpportunityAnexoCategoria] ([Codigo], [Nome], [Obrigatoria], [Ordem], [Ativa], [Teste], [Aba])
SELECT t.Codigo, t.Nome, 0, t.Ordem, 1, 0, N'ORCAMENTO'
FROM @Tipos t
WHERE NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexoCategoria] x WHERE x.Codigo = t.Codigo);
PRINT N'MUD-97: tipos de anexo incluídos: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 6 linhas ok (3 colunas novas, Número de envio da PAF e 2 tipos de anexo).
SELECT e.Item, e.Tipo AS Esperado,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN c.is_nullable = 1 AND TYPE_NAME(c.user_type_id) = e.Tipo THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (N'NumeroEngagementCriado', N'nvarchar'), (N'ReembolsoDespesas', N'nvarchar'), (N'ReservadoTextoOrcamento', N'nvarchar'), (N'NumEnvioPAF', N'bigint')) e (Item, Tipo)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Item
UNION ALL
SELECT e.Codigo, N'tipo de anexo',
       CASE WHEN c.Id IS NULL THEN N'FALTA' WHEN c.Ativa = 1 AND c.Aba = N'ORCAMENTO' THEN N'ok' ELSE N'DIVERGE' END
FROM (VALUES (N'ORC_PROPOSTA_FINAL'), (N'ORC_ACEITE_CLIENTE')) e (Codigo)
LEFT JOIN [HUB].[HUBOpportunityAnexoCategoria] c ON c.Codigo = e.Codigo;
GO

SET NOEXEC OFF;
GO

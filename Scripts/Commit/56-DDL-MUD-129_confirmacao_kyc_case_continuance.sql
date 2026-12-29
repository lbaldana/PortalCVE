SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-129: colunas ConfirmacaoEnvolvidosBck, CaseContinuanceDrms e NumeroDrmsAnterior (ajustes de 23/11, validação de 24/11)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-129_confirmacao_kyc_case_continuance.sql
-- ConfirmacaoEnvolvidosBck: aba KYC-BCK, abaixo da Pesquisa QSA, caixa "Confirma que foram inseridas todas as pessoas jurídicas e físicas que
-- terão envolvimento na prestação do trabalho?" (marcada grava Yes; Executivo e Central marcam; não é obrigatória).
-- CaseContinuanceDrms e NumeroDrmsAnterior: aba Risco-DRMS, abaixo dos status, "Case continuance?" (Sim/Não) e, com Sim, o número do DRMS
-- anterior (só a Central e o Administrador editam; não são obrigatórios).
-- Não altera dados. Rodar ANTES de publicar a API (a API nova lê as colunas: sem o 56, abrir qualquer solicitação dá erro).
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-129_rollback_confirmacao_kyc_case_continuance.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ConfirmacaoEnvolvidosBck') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ConfirmacaoEnvolvidosBck] NVARCHAR(10) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'CaseContinuanceDrms') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [CaseContinuanceDrms] BIT NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroDrmsAnterior') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [NumeroDrmsAnterior] NVARCHAR(50) NULL;
COMMIT TRANSACTION;
GO

-- A função de acesso usa SELECT O.*: recompilar para incluir as colunas novas (não altera dados)
IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NOT NULL
    EXEC sys.sp_refreshsqlmodule N'HUB.fn_GetOpportunitiesByUserAccess';
GO

-- Conferência: 3 linhas ok.
SELECT N'HUB.HUBOpportunities.' + x.Item AS Item,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN TYPE_NAME(c.user_type_id) = x.Tipo AND c.max_length = x.Tamanho AND c.is_nullable = 1 THEN N'ok' ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (1, N'ConfirmacaoEnvolvidosBck', N'nvarchar', 20), (2, N'CaseContinuanceDrms', N'bit', 1), (3, N'NumeroDrmsAnterior', N'nvarchar', 100)) AS x (Ordem, Item, Tipo, Tamanho)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = x.Item
ORDER BY x.Ordem;
GO

SET NOEXEC OFF;
GO

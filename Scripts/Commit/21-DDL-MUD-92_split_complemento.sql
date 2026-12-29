SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-92: Access Type na split (HUB.HUBOpportunitySplit)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-92_split_complemento.sql
-- Coluna nova: AccessType NVARCHAR(50) NULL - opção da lista gCRM_Access_Type__c; a API grava Default quando vem vazia
-- (a tela avisa quando o Client Service Level 3 é M&A). Split Percentage não muda de tipo: passa a ser calculada pela API.
-- Idempotente: só cria o que não existe. Não altera dados.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunitySplit', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.HUBOpportunitySplit não existe. Rode o Scripts/HUB/01 primeiro. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

IF COL_LENGTH(N'HUB.HUBOpportunitySplit', N'AccessType') IS NULL
    ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [AccessType] NVARCHAR(50) NULL;
PRINT N'MUD-92: coluna Access Type da split conferida.';
GO

-- Conferência: coluna ok e lista do Access Type com Default.
SELECT N'HUB.HUBOpportunitySplit.AccessType' AS Item,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN c.is_nullable = 1 AND TYPE_NAME(c.user_type_id) = N'nvarchar' AND c.max_length = 100 THEN N'ok' ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (1)) v (x)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunitySplit') AND c.name = N'AccessType'
UNION ALL
SELECT N'lista gCRM_Access_Type__c com a opção Default',
       CASE WHEN EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE NomeInterno = N'gCRM_Access_Type__c' AND Opcao = N'Default') THEN N'ok' ELSE N'FALTA' END;
GO

SET NOEXEC OFF;
GO

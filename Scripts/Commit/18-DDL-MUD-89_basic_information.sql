SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-89: Basic Information - encerramento (Closed) e Billing Arrangement com várias opções (HUB.HUBOpportunities)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-89_basic_information.sql
-- Colunas novas (NULL; o rascunho aceita vazio):
--   MotivoEncerramento      NVARCHAR(255)  NULL - opção da lista gCRM_Reason_for_Won_Lost_Abandoned__c (já carregada pelo 04)
--   ComentarioEncerramento  NVARCHAR(2000) NULL - texto livre, obrigatório no submit quando o Stage é Closed
--   BillingArrangementJson  NVARCHAR(MAX)  NULL - lista JSON ("[...]") com as opções escolhidas de gCRM_Billing_Arrangement__c
-- A coluna BillingArrangement (uma opção) não é apagada nem alterada: a API lê o valor antigo quando a coluna Json está vazia.
-- Nível de compatibilidade 120: a proteção da coluna Json só confere os colchetes (mesmo padrão da MUD-55 e da MUD-75).
-- Idempotente: só cria o que não existe. Não altera dados.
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

IF COL_LENGTH(N'HUB.HUBOpportunities', N'MotivoEncerramento') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [MotivoEncerramento] NVARCHAR(255) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ComentarioEncerramento') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ComentarioEncerramento] NVARCHAR(2000) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'BillingArrangementJson') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [BillingArrangementJson] NVARCHAR(MAX) NULL;

COMMIT TRANSACTION;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_BillingArrangementJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunities] ADD CONSTRAINT [CK_HUBOpportunities_BillingArrangementJson]
          CHECK ([BillingArrangementJson] IS NULL OR (LEFT([BillingArrangementJson], 1) = N''['' AND RIGHT([BillingArrangementJson], 1) = N'']''));');
GO

PRINT N'MUD-89: colunas de encerramento e Billing Arrangement conferidas.';
GO

-- Conferência 1: 3 linhas ok (a coluna Json com a restrição).
SELECT e.Coluna, TYPE_NAME(c.user_type_id) AS Tipo, c.max_length AS Tamanho, c.is_nullable AS AceitaNulo, cc.name AS Restricao,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN c.is_nullable = 1 AND TYPE_NAME(c.user_type_id) = N'nvarchar' AND c.max_length = e.Tamanho
                 AND (e.Coluna <> N'BillingArrangementJson' OR cc.name IS NOT NULL) THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (1, N'MotivoEncerramento', 510), (2, N'ComentarioEncerramento', 4000), (3, N'BillingArrangementJson', -1)) e (Ordem, Coluna, Tamanho)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Coluna
LEFT JOIN sys.check_constraints cc ON cc.parent_object_id = c.object_id AND cc.name = N'CK_HUBOpportunities_' + c.name
ORDER BY e.Ordem;

-- Conferência 2: listas usadas pela tela (Opcoes > 0 nas duas; no DEV vêm da carga do 04).
SELECT l.NomeInterno, COUNT(o.Id) AS Opcoes, CASE WHEN COUNT(o.Id) > 0 THEN N'ok' ELSE N'FALTA' END AS Situacao
FROM (VALUES (N'gCRM_Billing_Arrangement__c'), (N'gCRM_Reason_for_Won_Lost_Abandoned__c'), (N'StageName')) l (NomeInterno)
LEFT JOIN [HUB].[ERSOpcoesEscolha] o ON o.NomeInterno = l.NomeInterno
GROUP BY l.NomeInterno
ORDER BY l.NomeInterno;
GO

SET NOEXEC OFF;
GO

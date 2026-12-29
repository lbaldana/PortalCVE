SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-112 (rollback): desfaz só o que a MUD-112 criou.
-- Só com a API e o portal da versão anterior. Apaga as linhas da Pesquisa QSA, as marcações de anexo não aplicável e o id do cliente
-- gravado (o GUP gravado fica). Analista do BCK já gravado nas solicitações fica. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'AnalistaResponsavelBck';
IF OBJECT_ID(N'HUB.HUBOpportunityAnexoNaoAplicavel', N'U') IS NOT NULL
    DROP TABLE [HUB].[HUBOpportunityAnexoNaoAplicavel];
IF OBJECT_ID(N'HUB.HUBOpportunityPesquisaQsa', N'U') IS NOT NULL
    DROP TABLE [HUB].[HUBOpportunityPesquisaQsa];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ClienteId') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [ClienteId];
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO

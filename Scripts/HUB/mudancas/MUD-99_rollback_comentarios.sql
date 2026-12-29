SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-99 (rollback): retira a tabela de comentários. Apaga os comentários registrados.
-- Só com a API e o portal da versão anterior. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunityComentario', N'U') IS NOT NULL
    DROP TABLE [HUB].[HUBOpportunityComentario];
GO

SELECT CASE WHEN OBJECT_ID(N'HUB.HUBOpportunityComentario', N'U') IS NULL THEN N'tabela retirada' ELSE N'FALHA' END AS Situacao;
GO

SET NOEXEC OFF;
GO

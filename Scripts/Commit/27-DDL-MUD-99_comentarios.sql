SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-99: comentários da solicitação
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-99_comentarios.sql
-- Pré-requisitos: Scripts/HUB/01.
-- Tabela nova HUB.HUBOpportunityComentario, ligada à solicitação pelo Id da solicitação. Não altera dados existentes.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-99_rollback_comentarios.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF OBJECT_ID(N'HUB.HUBOpportunityComentario', N'U') IS NULL
    CREATE TABLE [HUB].[HUBOpportunityComentario]
    (
        [Id]               BIGINT IDENTITY(1,1) NOT NULL,
        [HUBOpportunityId] BIGINT NOT NULL,
        [Comentario]       NVARCHAR(MAX) NOT NULL,
        [CriadoPorEmail]   NVARCHAR(256) NOT NULL,
        [CriadoPorNome]    NVARCHAR(256) NULL,
        [DataCriacao]      DATETIME2 NOT NULL CONSTRAINT [DF_HUBOpportunityComentario_DataCriacao] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_HUBOpportunityComentario] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_HUBOpportunityComentario_HUBOpportunities] FOREIGN KEY ([HUBOpportunityId]) REFERENCES [HUB].[HUBOpportunities] ([Id])
    );

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HUBOpportunityComentario_Solicitacao_Data' AND object_id = OBJECT_ID(N'HUB.HUBOpportunityComentario'))
    CREATE NONCLUSTERED INDEX [IX_HUBOpportunityComentario_Solicitacao_Data]
        ON [HUB].[HUBOpportunityComentario] ([HUBOpportunityId], [DataCriacao] DESC);

COMMIT TRANSACTION;
GO

-- Conferência: 3 linhas ok (tabela, chave estrangeira, índice).
SELECT e.Item,
       CASE WHEN e.Existe = 1 THEN N'ok' ELSE N'FALTA' END AS Situacao
FROM (VALUES (N'tabela HUB.HUBOpportunityComentario', CASE WHEN OBJECT_ID(N'HUB.HUBOpportunityComentario', N'U') IS NULL THEN 0 ELSE 1 END),
             (N'FK_HUBOpportunityComentario_HUBOpportunities', CASE WHEN OBJECT_ID(N'HUB.FK_HUBOpportunityComentario_HUBOpportunities', N'F') IS NULL THEN 0 ELSE 1 END),
             (N'IX_HUBOpportunityComentario_Solicitacao_Data', CASE WHEN EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HUBOpportunityComentario_Solicitacao_Data' AND object_id = OBJECT_ID(N'HUB.HUBOpportunityComentario')) THEN 1 ELSE 0 END)) e (Item, Existe);
GO

SET NOEXEC OFF;
GO

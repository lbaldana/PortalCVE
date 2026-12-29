SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-93: armazenamento provisório do conteúdo dos anexos (HUB.HUBOpportunityAnexoConteudo)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-93_anexos_conteudo.sql
-- Pré-requisito: MUD-45 (tabela HUB.HUBOpportunityAnexo).
-- Tabela nova: o arquivo de cada anexo (PDF, JPG ou PNG até 10 MB, conferido pela API) fica no banco até haver repositório de
-- documentos. Um registro por anexo; apagar o anexo (só por script) apaga o conteúdo. A tela faz remoção lógica (o conteúdo fica).
-- Idempotente: só cria o que não existe. Não altera dados.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunityAnexo', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.HUBOpportunityAnexo não existe. Rode antes a MUD-45. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

IF OBJECT_ID(N'HUB.HUBOpportunityAnexoConteudo', N'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[HUBOpportunityAnexoConteudo]
    (
        [AnexoId]     BIGINT NOT NULL,
        [Conteudo]    VARBINARY(MAX) NOT NULL,
        [CreatedDate] DATETIME2(3) NOT NULL CONSTRAINT [DF_HUBOpportunityAnexoConteudo_CreatedDate] DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_HUBOpportunityAnexoConteudo] PRIMARY KEY CLUSTERED ([AnexoId]),
        CONSTRAINT [FK_HUBOpportunityAnexoConteudo_Anexo] FOREIGN KEY ([AnexoId]) REFERENCES [HUB].[HUBOpportunityAnexo] ([Id]) ON DELETE CASCADE
    );
    PRINT N'MUD-93: tabela HUB.HUBOpportunityAnexoConteudo criada.';
END
ELSE
    PRINT N'MUD-93: tabela HUB.HUBOpportunityAnexoConteudo já existe.';
GO

-- Conferência: 3 linhas ok.
SELECT v.Item,
       CASE WHEN v.Ordem = 1 AND OBJECT_ID(N'HUB.HUBOpportunityAnexoConteudo', N'U') IS NOT NULL THEN N'ok'
            WHEN v.Ordem = 2 AND EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_HUBOpportunityAnexoConteudo_Anexo' AND delete_referential_action = 1) THEN N'ok'
            WHEN v.Ordem = 3 AND (SELECT COUNT(*) FROM [HUB].[HUBOpportunityAnexoCategoria] WHERE Ativa = 1) > 0 THEN N'ok'
            ELSE N'FALTA' END AS Situacao
FROM (VALUES (1, N'tabela HUB.HUBOpportunityAnexoConteudo'), (2, N'chave para o anexo com exclusão em cascata'),
             (3, N'pelo menos um tipo de anexo ativo (MUD-32 e MUD-84)')) v (Ordem, Item)
ORDER BY v.Ordem;
GO

SET NOEXEC OFF;
GO

SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-112: KYC-BCK (id do cliente para o GUP, Pesquisa QSA, anexo marcado como não aplicável e lista do Analista do BCK)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-112_kyc_qsa_gup.sql
-- Pré-requisitos: Scripts/HUB/01 e MUD-45 (anexos).
-- Idempotente. Nível de compatibilidade 120. Não altera dados das solicitações. Rollback: MUD-112_rollback_kyc_qsa_gup.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL OR OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities, HUB.ERSOpcoesEscolha ou HUB.HUBOpportunityAnexoCategoria. Rode antes o Scripts/HUB/01 e a MUD-45. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

-- Cadastro do cliente (Client.Client.ClientID) achado pela consulta; sem FK: tabela de outro módulo
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ClienteId') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ClienteId] INT NULL;

IF OBJECT_ID(N'HUB.HUBOpportunityPesquisaQsa', N'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[HUBOpportunityPesquisaQsa]
    (
        [Id]               BIGINT IDENTITY(1,1) NOT NULL,
        [HUBOpportunityId] BIGINT NOT NULL,
        [NomeCompleto]     NVARCHAR(255) NOT NULL,
        [Funcao]           NVARCHAR(255) NOT NULL,
        [Cpf]              VARCHAR(11) NOT NULL,
        [Ordem]            INT NOT NULL,
        [CriadoPorEmail]   NVARCHAR(256) NOT NULL,
        [DataCriacao]      DATETIME2 NOT NULL CONSTRAINT [DF_HUBOpportunityPesquisaQsa_DataCriacao] DEFAULT SYSUTCDATETIME(),
        CONSTRAINT [PK_HUBOpportunityPesquisaQsa] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_HUBOpportunityPesquisaQsa_HUBOpportunities] FOREIGN KEY ([HUBOpportunityId]) REFERENCES [HUB].[HUBOpportunities] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_HUBOpportunityPesquisaQsa_HUBOpportunityId] ON [HUB].[HUBOpportunityPesquisaQsa] ([HUBOpportunityId]);
END

-- Tipo de anexo marcado pelo HUB como não aplicável à solicitação (sem arquivo); desfazer apaga a linha
IF OBJECT_ID(N'HUB.HUBOpportunityAnexoNaoAplicavel', N'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[HUBOpportunityAnexoNaoAplicavel]
    (
        [HUBOpportunityId] BIGINT NOT NULL,
        [CategoriaId]      INT NOT NULL,
        [MarcadoPorEmail]  NVARCHAR(256) NOT NULL,
        [DataMarcacao]     DATETIME2 NOT NULL CONSTRAINT [DF_HUBOpportunityAnexoNaoAplicavel_DataMarcacao] DEFAULT SYSUTCDATETIME(),
        CONSTRAINT [PK_HUBOpportunityAnexoNaoAplicavel] PRIMARY KEY CLUSTERED ([HUBOpportunityId], [CategoriaId]),
        CONSTRAINT [FK_HUBOpportunityAnexoNaoAplicavel_HUBOpportunities] FOREIGN KEY ([HUBOpportunityId]) REFERENCES [HUB].[HUBOpportunities] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_HUBOpportunityAnexoNaoAplicavel_Categoria] FOREIGN KEY ([CategoriaId]) REFERENCES [HUB].[HUBOpportunityAnexoCategoria] ([Id])
    );
END

COMMIT TRANSACTION;
GO

BEGIN TRANSACTION;

-- Analista responsável do BCK: lista (a tela mostra só o nome; o e-mail fica no texto da opção)
DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB');
IF NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'AnalistaResponsavelBck' AND [Opcao] = N'Edson Terayama <eterayama@deloitte.com>')
    INSERT INTO [HUB].[ERSOpcoesEscolha] ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, N'Analista responsavel BCK', N'AnalistaResponsavelBck', N'AnalistaResponsavel', N'Picklist', 0, NULL, 0, 1, N'Edson Terayama <eterayama@deloitte.com>', NULL);
PRINT N'MUD-112: opção do Analista do BCK incluída: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 4 linhas ok e lista com 1 opção.
SELECT N'ClienteId' AS Item, CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'ClienteId') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao
UNION ALL SELECT N'HUBOpportunityPesquisaQsa', CASE WHEN OBJECT_ID(N'HUB.HUBOpportunityPesquisaQsa', N'U') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'HUBOpportunityAnexoNaoAplicavel', CASE WHEN OBJECT_ID(N'HUB.HUBOpportunityAnexoNaoAplicavel', N'U') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'AnalistaResponsavelBck', CASE WHEN EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'AnalistaResponsavelBck') THEN N'ok' ELSE N'FALTA' END;
GO

SET NOEXEC OFF;
GO

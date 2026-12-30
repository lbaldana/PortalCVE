SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-131: tabela HUB.HUBOpportunityGupHistory (histórico de alterações da GUP)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-131_historico_gup.sql
-- Uma linha por GUP validada no HUB. Não altera dados existentes.
-- Pré-requisitos: Scripts/HUB/01. Idempotente.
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
IF OBJECT_ID(N'HUB.HUBOpportunityGupHistory', N'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[HUBOpportunityGupHistory]
    (
        [Id]                      BIGINT IDENTITY(1,1) NOT NULL,
        [HUBOpportunityId]        BIGINT NOT NULL,
        [GupAnterior]             NVARCHAR(255) NULL,      -- cliente sem GUP antes da alteração
        [GupNovo]                 NVARCHAR(255) NOT NULL,
        [NomeUsuarioAlteracao]    NVARCHAR(256) NOT NULL,
        [DataHoraAlteracao]       DATETIME2 NOT NULL CONSTRAINT [DF_HUBOpportunityGupHistory_DataHoraAlteracao] DEFAULT SYSUTCDATETIME(),
        [StatusCadastroAlteracao] INT NOT NULL,            -- ClientStatusEnum no momento da alteração
        [UsuarioValidacaoGup]     NVARCHAR(256) NOT NULL,
        CONSTRAINT [PK_HUBOpportunityGupHistory] PRIMARY KEY CLUSTERED ([Id]),
        -- Sem ON DELETE CASCADE: o histórico não é apagado junto com a solicitação
        CONSTRAINT [FK_HUBOpportunityGupHistory_HUBOpportunities] FOREIGN KEY ([HUBOpportunityId]) REFERENCES [HUB].[HUBOpportunities] ([Id])
    );

    CREATE INDEX [IX_HUBOpportunityGupHistory_Opportunity]
        ON [HUB].[HUBOpportunityGupHistory] ([HUBOpportunityId], [DataHoraAlteracao] DESC);
END
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO

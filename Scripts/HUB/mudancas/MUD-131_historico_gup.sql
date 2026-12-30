SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-131: tabela HUB.HUBOpportunityGupHistory (histórico de alterações da GUP)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-131_historico_gup.sql
-- Uma linha por alteração de GUP; o e-mail de validação fica vazio até a validação.
-- ATENÇÃO: se a tabela já existir, é APAGADA e recriada. O histórico gravado nela se perde.
-- Pré-requisitos: Scripts/HUB/01. Pode ser rodado mais de uma vez.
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

-- Mostra o que será perdido (salvar com Save Results As, se precisar)
IF OBJECT_ID(N'HUB.HUBOpportunityGupHistory', N'U') IS NOT NULL
    EXEC (N'SELECT * FROM [HUB].[HUBOpportunityGupHistory] ORDER BY [Id];');
GO

BEGIN TRANSACTION;
IF OBJECT_ID(N'HUB.HUBOpportunityGupHistory', N'U') IS NOT NULL
    DROP TABLE [HUB].[HUBOpportunityGupHistory];

CREATE TABLE [HUB].[HUBOpportunityGupHistory]
(
    [Id]                      BIGINT IDENTITY(1,1) NOT NULL,
    [HUBOpportunityId]        BIGINT NOT NULL,
    [GupAnterior]             NVARCHAR(255) NULL,      -- cliente sem GUP antes da alteração
    [GupNovo]                 NVARCHAR(255) NOT NULL,
    [UsuarioAlteracaoGup]     NVARCHAR(256) NOT NULL,  -- e-mail de quem alterou
    [DataHoraAlteracao]       DATETIME2 NOT NULL CONSTRAINT [DF_HUBOpportunityGupHistory_DataHoraAlteracao] DEFAULT SYSUTCDATETIME(),
    [StatusCadastroAlteracao] INT NOT NULL,            -- ClientStatusEnum no momento da alteração
    [UsuarioValidacaoGup]     NVARCHAR(256) NULL,      -- e-mail de quem validou
    CONSTRAINT [PK_HUBOpportunityGupHistory] PRIMARY KEY CLUSTERED ([Id]),
    -- Sem ON DELETE CASCADE: o histórico não é apagado junto com a solicitação
    CONSTRAINT [FK_HUBOpportunityGupHistory_HUBOpportunities] FOREIGN KEY ([HUBOpportunityId]) REFERENCES [HUB].[HUBOpportunities] ([Id])
);

CREATE INDEX [IX_HUBOpportunityGupHistory_Opportunity]
    ON [HUB].[HUBOpportunityGupHistory] ([HUBOpportunityId], [DataHoraAlteracao] DESC);
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO

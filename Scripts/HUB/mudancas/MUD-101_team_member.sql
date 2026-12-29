SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-101: Team Member da solicitação (captura de dados; não concede acesso)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-101_team_member.sql
-- Pré-requisitos: Scripts/HUB/01.
-- Tabela nova HUB.HUBOpportunityTeamMember e listas TeamMemberPapelOportunidade e TeamMemberPapelSalesCredit em HUB.ERSOpcoesEscolha.
-- A regra de acesso (HUB.fn_GetOpportunitiesByUserAccess) não muda. Não altera dados existentes.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-101_rollback_team_member.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities ou HUB.ERSOpcoesEscolha. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NULL
    CREATE TABLE [HUB].[HUBOpportunityTeamMember]
    (
        [Id]                     BIGINT IDENTITY(1,1) NOT NULL,
        [HUBOpportunityId]       BIGINT NOT NULL,
        [UsuarioEmail]           NVARCHAR(256) NOT NULL,
        [UsuarioNome]            NVARCHAR(256) NULL,
        [PapelOportunidade]      NVARCHAR(100) NULL,
        [ParticipacaoPercentual] DECIMAL(5,2) NULL,
        [PapelSalesCredit]       NVARCHAR(100) NULL,
        [SalesCreditPercentual]  DECIMAL(5,2) NULL,
        [AcessoOportunidade]     NVARCHAR(20) NULL,
        [TeamAdmin]              BIT NOT NULL CONSTRAINT [DF_HUBOpportunityTeamMember_TeamAdmin] DEFAULT (0),
        [Ativo]                  BIT NOT NULL CONSTRAINT [DF_HUBOpportunityTeamMember_Ativo] DEFAULT (1),
        [CriadoPorEmail]         NVARCHAR(256) NOT NULL,
        [DataCriacao]            DATETIME2 NOT NULL CONSTRAINT [DF_HUBOpportunityTeamMember_DataCriacao] DEFAULT (SYSDATETIME()),
        CONSTRAINT [PK_HUBOpportunityTeamMember] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_HUBOpportunityTeamMember_HUBOpportunities] FOREIGN KEY ([HUBOpportunityId]) REFERENCES [HUB].[HUBOpportunities] ([Id]) ON DELETE CASCADE
    );

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HUBOpportunityTeamMember_Solicitacao' AND object_id = OBJECT_ID(N'HUB.HUBOpportunityTeamMember'))
    CREATE NONCLUSTERED INDEX [IX_HUBOpportunityTeamMember_Solicitacao] ON [HUB].[HUBOpportunityTeamMember] ([HUBOpportunityId]);

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB');
DECLARE @Opcoes TABLE ([Campo] NVARCHAR(200), [NomeInterno] NVARCHAR(200), [Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Campo], [NomeInterno], [Ordem], [Opcao]) VALUES
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 1, N'None'),
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 2, N'Pursuit Coach'),
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 3, N'Pursuit Primary'),
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 4, N'Pursuit Support'),
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 5, N'Sales Executive'),
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 6, N'Referred by'),
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 7, N'Business Development Representative'),
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 8, N'Catalyst Coach'),
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 9, N'Growth Platform Manager / Channel Sales'),
    (N'Papel na oportunidade', N'TeamMemberPapelOportunidade', 10, N'Lead Sales Executive'),
    (N'Papel de sales credit', N'TeamMemberPapelSalesCredit', 1, N'None'),
    (N'Papel de sales credit', N'TeamMemberPapelSalesCredit', 2, N'Originator Lead'),
    (N'Papel de sales credit', N'TeamMemberPapelSalesCredit', 3, N'Primary');
-- Lista de sales credit já existente (o 32, MUD-104, troca as opções depois): não mexe, para rodar de novo não desfazer o 32
IF EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TeamMemberPapelSalesCredit')
    DELETE FROM @Opcoes WHERE [NomeInterno] = N'TeamMemberPapelSalesCredit';

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = o.[NomeInterno] AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, o.[Campo], o.[NomeInterno], o.[NomeInterno], N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);
PRINT N'MUD-101: opções de lista incluídas ou alteradas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: tabela e índice ok; TeamMemberPapelOportunidade 10 opções; TeamMemberPapelSalesCredit 3 (4 depois do 32, MUD-104).
SELECT N'tabela HUB.HUBOpportunityTeamMember' AS Item, CASE WHEN OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao
UNION ALL
SELECT N'IX_HUBOpportunityTeamMember_Solicitacao', CASE WHEN EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HUBOpportunityTeamMember_Solicitacao' AND object_id = OBJECT_ID(N'HUB.HUBOpportunityTeamMember')) THEN N'ok' ELSE N'FALTA' END;

SELECT [NomeInterno], COUNT(*) AS Opcoes
FROM [HUB].[ERSOpcoesEscolha]
WHERE [NomeInterno] IN (N'TeamMemberPapelOportunidade', N'TeamMemberPapelSalesCredit')
GROUP BY [NomeInterno] ORDER BY [NomeInterno];
GO

SET NOEXEC OFF;
GO
